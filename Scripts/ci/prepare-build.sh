#!/usr/bin/env bash
set -euo pipefail

mode="${1:-}"
platform="${2:-Windows}"
if [[ "$mode" != prerelease && "$mode" != release ]]; then
  echo "Usage: $0 prerelease|release [Windows|Linux|Web]" >&2
  exit 2
fi

: "${VERSION_TAG:?VERSION_TAG must be a tag such as v0.1.7}"
if [[ ! "$VERSION_TAG" =~ ^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$ ]]; then
  echo "::error::Invalid VERSION_TAG: $VERSION_TAG"
  exit 1
fi

case "$platform" in
  Windows)
    build_dir='build/StandaloneWindows64'
    app_name="CatFishing-Windows-${VERSION_TAG}"
    executable='StandaloneWindows64.exe'
    data_dir='StandaloneWindows64_Data'
    ;;
  Linux)
    build_dir='build/StandaloneLinux64'
    app_name="CatFishing-Linux-${VERSION_TAG}"
    executable='StandaloneLinux64'
    data_dir='StandaloneLinux64_Data'
    ;;
  Web|WebGL)
    platform='Web'
    web_index=''
    if [[ -d 'build/WebGL' ]]; then
      web_index="$(find 'build/WebGL' -type f -name index.html -print -quit)"
    fi
    if [[ -z "$web_index" && -d 'build' ]]; then
      web_index="$(find 'build' -type f -name index.html -print -quit)"
    fi
    if [[ -n "$web_index" ]]; then
      build_dir="$(dirname "$web_index")"
    else
      build_dir='build/WebGL'
    fi
    app_name="CatFishing-Web-${VERSION_TAG}"
    ;;
  *)
    echo "::error::Unsupported platform '$platform'. Use Windows, Linux, or Web."
    exit 2
    ;;
esac

if [[ ! -d "$build_dir" ]]; then
  echo "::error::Unity build directory missing: $build_dir"
  exit 1
fi

if [[ "$platform" == Web ]]; then
  if [[ ! -f "$build_dir/index.html" ]]; then
    echo '::error::Could not find the WebGL index.html under build/.'
    echo 'Unity build output (up to 6 directory levels):' >&2
    if [[ -d 'build' ]]; then
      find 'build' -maxdepth 6 -print | sort >&2
    else
      echo 'The build/ directory does not exist.' >&2
    fi
    exit 1
  fi
else
  if [[ ! -f "$build_dir/$executable" ]]; then
    echo "::error::Unity executable missing: $build_dir/$executable"
    exit 1
  fi
  if [[ ! -d "$build_dir/$data_dir" ]]; then
    echo "::error::Unity data directory missing: $build_dir/$data_dir"
    exit 1
  fi
fi

dist_dir='dist'
package_dir="$dist_dir/$app_name"
rm -rf "$dist_dir"
mkdir -p "$package_dir"
cp -a "$build_dir/." "$package_dir/"

if [[ "$platform" == Windows ]]; then
  mv "$package_dir/$executable" "$package_dir/${app_name}.exe"
  mv "$package_dir/$data_dir" "$package_dir/${app_name}_Data"
elif [[ "$platform" == Linux ]]; then
  mv "$package_dir/$executable" "$package_dir/$app_name"
  mv "$package_dir/$data_dir" "$package_dir/${app_name}_Data"
  chmod +x "$package_dir/$app_name"
fi

echo "Prepared $package_dir"

if [[ "$mode" == release ]]; then
  release_dir='release-assets'
  zip_name="CatFishing-${VERSION_TAG}-${platform}.zip"
  rm -rf "$release_dir"
  mkdir -p "$release_dir"
  (cd "$dist_dir" && zip -qr "../$release_dir/$zip_name" "$app_name")
  if [[ ! -s "$release_dir/$zip_name" ]]; then
    echo "::error::Release ZIP was not created: $release_dir/$zip_name"
    exit 1
  fi
  echo "Created $release_dir/$zip_name"
fi
