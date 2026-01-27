#!/bin/bash
NAMESPACE="${1:-codebase_b688_app}"
docker build -t "$NAMESPACE" .