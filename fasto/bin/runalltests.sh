#!/bin/bash
script_to_run="$(dirname "$0")/runtests_less_printing.sh"

# List of test folders
test_folders=(
    "newtests/other/success"
    "newtests/other/fail"
    "newtests/polymorphism/success"
    "newtests/polymorphism/fail"
    "newtests/sumtypes/success"
    "newtests/sumtypes/fail"
    "newtests/type_alias/success"
    "newtests/type_alias/fail"
    "newtests/tuple/success"
    "newtests/tuple/fail"
)

# Function to run tests
run_tests() {
    local flag=$1
    local description=$2
    local all_passed=true

    echo "=== Running Fasto test programs (${description}) ==="
    if ! $script_to_run $flag; then
        all_passed=false
    fi

    for folder in "${test_folders[@]}"; do
        if ! $script_to_run $flag "$folder"; then
            all_passed=false
        fi
    done

    if [ "$all_passed" = true ]; then
        echo -e "\033[92mAll tests pass\033[0m"
    else
        echo -e "\033[91mSome tests failed\033[0m"
    fi
}

# Run tests for each mode
run_tests "" "compiled"
run_tests "-o" "compiled, with optimizations"
run_tests "-i" "interpreted"