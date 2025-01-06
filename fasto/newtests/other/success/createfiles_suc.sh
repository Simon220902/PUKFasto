#!/bin/bash

# Get the directory where the script is located
script_dir="$(dirname "$0")"

# Loop through each .fo file in the same directory as the script
for file in "$script_dir"/*.fo; do
    # Check if any .fo files exist
    if [ -f "$file" ]; then
        # Strip the .fo extension to get the base filename
        base_name="${file%.fo}"
        
        # Create the .in and .out files with the same base name
        touch "${base_name}.in"
        touch "${base_name}.out"

        echo "Created ${base_name}.in and ${base_name}.out"
    fi
done