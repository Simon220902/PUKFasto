#!/bin/bash

# Get the first commit hash
FIRST_COMMIT_HASH=$(git rev-list --max-parents=0 HEAD)

# Get the latest commit hash (HEAD)
LAST_COMMIT_HASH="HEAD"

# Generate the diff between the first and last commit with a summary of lines added/removed
git diff --stat $FIRST_COMMIT_HASH $LAST_COMMIT_HASH