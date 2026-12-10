#!/usr/bin/env bash
set -euo pipefail

fail() { echo "::error::$*" >&2; exit 1; }
semver='^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$'

tag_for() {
  local tags
  mapfile -t tags < <(git tag --points-at "$1" --list 'v*' | grep -E "$semver" || true)

  if ((${#tags[@]} == 0)); then
    return 0
  fi
  ((${#tags[@]} == 1)) || fail "Expected at most one semantic-version tag on $1; found ${#tags[@]}"

  printf '%s\n' "${tags[0]}"
}

if [[ "${GITHUB_EVENT_NAME:-push}" == pull_request_target ]]; then
  [[ -n "${PR_HEAD_REPOSITORY:-}" && -n "${TARGET_REPOSITORY:-}" && "$PR_HEAD_REPOSITORY" == "$TARGET_REPOSITORY" ]] || fail 'PRs must originate from this repository.'
  [[ "${BASE_REF:-}" == main && "${PR_HEAD_REF:-}" == pre-release ]] || fail 'Only pre-release can be promoted to main.'
  [[ "$PR_HEAD_SHA" == "$(git rev-parse refs/remotes/origin/pre-release)" ]] || fail 'Update the PR to the latest pre-release commit.'

  tag="$(tag_for "$PR_HEAD_SHA")"
  if [[ -z "$tag" ]]; then
    echo "::notice::No semantic-version tag is associated with $PR_HEAD_SHA; release build will be skipped."
    echo 'tag=' >> "$GITHUB_OUTPUT"
    echo 'publish=false' >> "$GITHUB_OUTPUT"
    exit 0
  fi

  echo "tag=$tag" >> "$GITHUB_OUTPUT"
  echo 'publish=false' >> "$GITHUB_OUTPUT"
  exit 0
fi

[[ "${GITHUB_EVENT_NAME:-push}" == push && "${GITHUB_REF:-}" == refs/heads/main ]] || fail 'Expected a push to main.'
read -r merge_commit first_parent promoted_sha extra <<< "$(git rev-list --parents -n 1 "$GITHUB_SHA")"
[[ -n "${promoted_sha:-}" && -z "${extra:-}" ]] || fail 'Promote with Create a merge commit.'
pre_release_sha="$(git rev-parse refs/remotes/origin/pre-release)"

[[ "$promoted_sha" == "$pre_release_sha" ]] || fail 'The promoted commit is not the current pre-release tip.'
[[ "$(git rev-parse "${promoted_sha}^{tree}")" == "$(git rev-parse "${GITHUB_SHA}^{tree}")" ]] || fail 'The main merge result differs from the tested pre-release tree.'

tag="$(tag_for "$promoted_sha")"
if [[ -z "$tag" ]]; then
  echo "::notice::No semantic-version tag is associated with $promoted_sha; release build will be skipped."
  echo 'tag=' >> "$GITHUB_OUTPUT"
  echo 'publish=false' >> "$GITHUB_OUTPUT"
  exit 0
fi

if gh release view "$tag" --repo "$GITHUB_REPOSITORY" >/dev/null 2>&1; then publish=false; else publish=true; fi
echo "tag=$tag" >> "$GITHUB_OUTPUT"
echo "publish=$publish" >> "$GITHUB_OUTPUT"
