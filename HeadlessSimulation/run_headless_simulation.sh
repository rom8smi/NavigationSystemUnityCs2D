#!/bin/sh
set -e

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
CALLER_CWD="$(pwd)"
CONFIGS_DIR="$SCRIPT_DIR/configs"
PROJECT_FILE="$SCRIPT_DIR/NavigationHeadless.csproj"

list_configs() {
    echo "Available headless simulation configs ($CONFIGS_DIR):"
    found_any=0
    if [ -d "$CONFIGS_DIR" ]; then
        for cfg in "$CONFIGS_DIR"/*.json; do
            if [ -f "$cfg" ]; then
                cfg_base="$(basename "$cfg" .json)"
                echo "  - $cfg_base ($cfg)"
                found_any=1
            fi
        done
    fi
    if [ "$found_any" -eq 0 ]; then
        echo "  (none found)"
    fi
}

to_abs_from_caller_cwd() {
    case "$1" in
        /*) printf "%s\n" "$1" ;;
        *) printf "%s/%s\n" "$CALLER_CWD" "$1" ;;
    esac
}

canonicalize_existing_file() {
    dir_part="$(dirname "$1")"
    base_part="$(basename "$1")"
    abs_dir="$(cd "$dir_part" && pwd)"
    printf "%s/%s\n" "$abs_dir" "$base_part"
}

resolve_config_path() {
    raw_name="$1"
    caller_candidate="$(to_abs_from_caller_cwd "$raw_name")"
    if [ -f "$caller_candidate" ]; then
        canonicalize_existing_file "$caller_candidate"
        return 0
    fi
    if [ -f "$SCRIPT_DIR/$raw_name" ]; then
        canonicalize_existing_file "$SCRIPT_DIR/$raw_name"
        return 0
    fi
    if [ -f "$CONFIGS_DIR/$raw_name" ]; then
        canonicalize_existing_file "$CONFIGS_DIR/$raw_name"
        return 0
    fi
    if [ -f "$CONFIGS_DIR/$raw_name.json" ]; then
        canonicalize_existing_file "$CONFIGS_DIR/$raw_name.json"
        return 0
    fi
    return 1
}

requires_value_option() {
    case "$1" in
        --config|--output-dir|--scene|--mode|--crowd-solver|--nav-mesh-builder|--correctness-sample-interval|--steps|--sim-seconds|--delta|--seed|--debug-agents-mover-interval|--report-interval|--cpu-budget|--max-wall-seconds|--parity-summary)
            return 0
            ;;
        *)
            return 1
            ;;
    esac
}

USE_DEBUG=0
FORCE_BUILD=0
LIST_CONFIGS=0
SHOW_HELP=0
CONFIG_SPECIFIED=""
PENDING_VALUE_OPTION=""

count="$#"
index=0
while [ "$index" -lt "$count" ]; do
    arg="$1"
    shift
    index=$((index + 1))

    if [ -n "$PENDING_VALUE_OPTION" ]; then
        opt="$PENDING_VALUE_OPTION"
        PENDING_VALUE_OPTION=""
        if [ "$opt" = "--config" ]; then
            if [ -n "$CONFIG_SPECIFIED" ]; then
                echo "Error: Multiple configs specified ('$CONFIG_SPECIFIED' and '$arg')." >&2
                exit 1
            fi
            CONFIG_SPECIFIED="$arg"
        elif [ "$opt" = "--output-dir" ] || [ "$opt" = "--parity-summary" ]; then
            resolved_path="$(to_abs_from_caller_cwd "$arg")"
            set -- "$@" "$opt" "$resolved_path"
        else
            set -- "$@" "$opt" "$arg"
        fi
        continue
    fi

    if [ "$arg" = "--debug" ]; then
        USE_DEBUG=1
    elif [ "$arg" = "--build" ]; then
        FORCE_BUILD=1
    elif [ "$arg" = "--list-configs" ]; then
        LIST_CONFIGS=1
    elif [ "$arg" = "--help" ] || [ "$arg" = "-h" ]; then
        SHOW_HELP=1
    elif requires_value_option "$arg"; then
        PENDING_VALUE_OPTION="$arg"
    else
        case "$arg" in
            -*)
                set -- "$@" "$arg"
                ;;
            *)
                if [ -n "$CONFIG_SPECIFIED" ]; then
                    echo "Error: Unexpected positional argument '$arg' (config already set to '$CONFIG_SPECIFIED')." >&2
                    exit 1
                fi
                CONFIG_SPECIFIED="$arg"
                ;;
        esac
    fi
done

if [ -n "$PENDING_VALUE_OPTION" ]; then
    echo "Error: Missing value for $PENDING_VALUE_OPTION." >&2
    exit 1
fi

if [ "$LIST_CONFIGS" -eq 1 ]; then
    list_configs
    exit 0
fi

if [ "$USE_DEBUG" -eq 1 ]; then
    BUILD_CONFIG="Debug"
else
    BUILD_CONFIG="Release"
fi

export DOTNET_CLI_TELEMETRY_OPTOUT="${DOTNET_CLI_TELEMETRY_OPTOUT:-1}"
export DOTNET_NOLOGO="${DOTNET_NOLOGO:-1}"
if [ -z "$HOME" ] || [ ! -w "$HOME" ]; then
    FALLBACK_HOME="${DOTNET_CLI_HOME:-/tmp/dotnet_home}"
    export HOME="$FALLBACK_HOME"
    export DOTNET_CLI_HOME="$FALLBACK_HOME"
    export XDG_DATA_HOME="${XDG_DATA_HOME:-$FALLBACK_HOME/.local/share}"
    mkdir -p "$HOME" "$XDG_DATA_HOME"
fi

DLL_PATH="$SCRIPT_DIR/bin/$BUILD_CONFIG/net10.0/NavigationHeadless.dll"

if [ "$SHOW_HELP" -eq 1 ]; then
    echo "Usage: $(basename "$0") [config_name_or_path] [--debug] [--build] [--list-configs] [override options...]"
    list_configs
    if [ -f "$DLL_PATH" ]; then
        dotnet "$DLL_PATH" --help
    fi
    exit 0
fi

if [ -n "$CONFIG_SPECIFIED" ]; then
    RESOLVED_CONFIG="$(resolve_config_path "$CONFIG_SPECIFIED")" || {
        echo "Config not found: $CONFIG_SPECIFIED" >&2
        list_configs >&2
        exit 1
    }
else
    RESOLVED_CONFIG="$(resolve_config_path "default")" || {
        echo "Default config not found in $CONFIGS_DIR/default.json" >&2
        exit 1
    }
fi

if [ "$FORCE_BUILD" -eq 1 ] || [ ! -f "$DLL_PATH" ]; then
    dotnet build "$PROJECT_FILE" -c "$BUILD_CONFIG" --disable-build-servers -m:1
fi

set -- --config "$RESOLVED_CONFIG" "$@"

cd "$SCRIPT_DIR"
exec dotnet "$DLL_PATH" "$@"
