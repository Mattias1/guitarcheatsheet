#!/bin/sh

# Clean up old build if present
rm -rf ./publish

# Build application
dotnet publish guitarcheatsheet.frontend -c Release -o ./publish
