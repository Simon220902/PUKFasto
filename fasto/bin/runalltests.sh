#!/bin/bash

script_to_run="$(dirname "$0")/runtests2.sh"

$script_to_run 
$script_to_run "-o"
$script_to_run "-i" 

$script_to_run "OLD_newtests"
$script_to_run "-o" "OLD_newtests"
$script_to_run "-i" "OLD_newtests"
