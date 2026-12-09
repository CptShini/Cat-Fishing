#!/usr/bin/env bash
set -euo pipefail

mode="${1:-}"
[[ "$mode" == prerelease || "$mode" == release ]] || { echo "Usage: $0 prerelease|release" >&2; exit 2; }

if [[ -z "${DISCORD_WEBHOOK_URL:-}" ]]; then
  echo "::warning::Discord webhook secret is empty; skipping notification."
  exit 0
fi

: "${VERSION_TAG:?VERSION_TAG is required}"
: "${RUN_URL:?RUN_URL is required}"

build_status="${BUILD_STATUS:-success}"
platforms="${BUILT_PLATFORMS:-Windows, Linux, Web}"

if [[ "$mode" == prerelease ]]; then
  if [[ "$build_status" == "success" ]]; then
    commit="${VERSION_SHA:-${GITHUB_SHA:-}}"
    commit="${commit:0:7}"
    artifact_url="${ARTIFACT_URL:-$RUN_URL}"

    content="$(jq -n --arg tag "$VERSION_TAG" --arg url "$artifact_url" --arg run "$RUN_URL" --arg commit "$commit" --arg platforms "$platforms" \
        '{content: ("**CatFishing pre-release " + $tag + " is ready!**\n\n" + "Platforms: " + $platforms + "\n" + "[Download build artifacts](" + $url + ")\n" + "[View workflow logs](" + $run + ")\n" + "Commit: `" + $commit + "`")}')"
  else
    content="$(jq -n --arg tag "$VERSION_TAG" --arg run "$RUN_URL" --arg platforms "$platforms" \
        '{content: ("**CatFishing pre-release " + $tag + " build failed.**\n\n" + "Platforms: " + $platforms + "\n" + "[View workflow logs](" + $run + ")")}')"
  fi
else
  if [[ "$build_status" == "success" ]]; then
    : "${RELEASE_URL:?RELEASE_URL is required}"

    content="$(jq -n --arg tag "$VERSION_TAG" --arg url "$RELEASE_URL" --arg run "$RUN_URL" --arg platforms "$platforms" \
        '{content: ("**CatFishing " + $tag + " has been released!**\n\n" + "Platforms: " + $platforms + "\n" + "[Download release](" + $url + ")\n" + "[View workflow logs](" + $run + ")")}')"
  else
    content="$(jq -n --arg tag "$VERSION_TAG" --arg run "$RUN_URL" --arg platforms "$platforms" \
        '{content: ("**CatFishing " + $tag + " release build failed.**\n\n" + "Platforms: " + $platforms + "\n" + "[View workflow logs](" + $run + ")")}')"
  fi
fi

curl --fail-with-body --silent --show-error \
  -H 'Content-Type: application/json' \
  -d "$content" \
  "$DISCORD_WEBHOOK_URL"
