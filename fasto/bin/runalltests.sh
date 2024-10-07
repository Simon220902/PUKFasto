#!/bin/bash

script_to_run="$(dirname "$0")/runtests2.sh"

$script_to_run 
$script_to_run "-o"
$script_to_run "-i" 

$script_to_run "newtests"
$script_to_run "-o" "newtests"
$script_to_run "-i" "newtests"
