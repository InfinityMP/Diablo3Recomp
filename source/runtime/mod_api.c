// Loads the player's mod (runtime/mod_api.h).
#include "mod_api.h"

#include <stdio.h>
#include <stdlib.h>
#ifdef _WIN32
#include <windows.h>
#else
#include <dlfcn.h>
#endif

extern volatile int g_rt_unwind;  // runtime/kernel.c

static ModFindService g_find;

static void set_find_service(ModFindService find) { g_find = find; }

Service *mod_find_service(const char *name) { return g_find ? g_find(name) : NULL; }

static ModStart open_mod(const char *path, char *why, size_t n) {
#ifdef _WIN32
    HMODULE h = LoadLibraryA(path);
    if (!h) { snprintf(why, n, "it can't be loaded (error %lu)", GetLastError()); return NULL; }
    ModStart start = (ModStart)(void *)GetProcAddress(h, MOD_ENTRY);
#else
    void *h = dlopen(path, RTLD_NOW | RTLD_LOCAL);
    if (!h) { snprintf(why, n, "%s", dlerror()); return NULL; }
    ModStart start = (ModStart)dlsym(h, MOD_ENTRY);
#endif
    if (!start) snprintf(why, n, "it is not a mod for this program");
    return start;
}

void mod_load(void) {
    const char *path = getenv("D3_MOD");
    if (!path || !*path) return;
    static const ModApi api = {
        .version = MOD_API_VERSION,
        .size = sizeof(ModApi),
        .service_new = service_new,
        .service_lookup = service_lookup,
        .event_pair = kernel_create_event_pair,
        .stopping = &g_rt_unwind,
        .set_find_service = set_find_service,
    };
    char text[512] = "";
    ModStart start = open_mod(path, text, sizeof text);
    const char *why = start ? start(&api) : text;
    if (why) {
        fprintf(stderr, "[mod] not started: %s\n", why);
        exit(MOD_EXIT_FAILED);
    }
    LOG("[mod] loaded\n");
}
