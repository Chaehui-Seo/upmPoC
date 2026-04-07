#!/bin/bash

# Build XCFramework for UPMPoC
# Usage: cd ios/UPMPoC && ../scripts/build-universal-dynamic.sh

set -e

PROJECT_NAME="UPMPoC"
SCHEME="${PROJECT_NAME}"

DEVICE_ARCHIVE="./build/iphoneos.xcarchive"
SIMULATOR_ARCHIVE="./build/iphonesimulator.xcarchive"
OUTPUT_DIR="./build"

echo "=== Archiving for iphoneos ==="
xcodebuild archive \
    -scheme "${SCHEME}" \
    -archivePath "${DEVICE_ARCHIVE}" \
    -sdk iphoneos \
    SKIP_INSTALL=NO \
    BUILD_LIBRARY_FOR_DISTRIBUTION=YES

echo "=== Archiving for iphonesimulator ==="
xcodebuild archive \
    -scheme "${SCHEME}" \
    -archivePath "${SIMULATOR_ARCHIVE}" \
    -sdk iphonesimulator \
    SKIP_INSTALL=NO \
    BUILD_LIBRARY_FOR_DISTRIBUTION=YES

echo "=== Creating XCFramework ==="
xcodebuild -create-xcframework \
    -framework "${DEVICE_ARCHIVE}/Products/Library/Frameworks/${PROJECT_NAME}.framework" \
    -debug-symbols "${DEVICE_ARCHIVE}/dSYMs/${PROJECT_NAME}.framework.dSYM" \
    -framework "${SIMULATOR_ARCHIVE}/Products/Library/Frameworks/${PROJECT_NAME}.framework" \
    -debug-symbols "${SIMULATOR_ARCHIVE}/dSYMs/${PROJECT_NAME}.framework.dSYM" \
    -output "${OUTPUT_DIR}/${PROJECT_NAME}.xcframework"

echo "=== Done: ${OUTPUT_DIR}/${PROJECT_NAME}.xcframework ==="
