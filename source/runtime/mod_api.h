// The mod interface: a mod is a library (.dll / .so) that stands in for some of the Switch services the game asks for.
// The same on every system.
//
// D3_MOD=<file>: loaded once, at the start, before any of the game runs (runtime/mod_api.c). The program ends with exit
// code MOD_EXIT_FAILED when it can't be: the player asked for a mod, so the game doesn't start without it unnoticed.
// The library exports one function, MOD_ENTRY, given the runtime's table; it returns NULL when all is well, or one line
// on what is wrong.
//
// What a mod relies on: this table and the structures in ipc.h (IpcReq, IpcResp, Service) and kernel.h (KObject).
// A change to any of them needs a new MOD_API_VERSION. New fields go at the table's end, with its size.
#pragma once
#include "ipc.h"

#define MOD_API_VERSION 1
#define MOD_ENTRY "d3_mod_start"
#define MOD_EXIT_FAILED 86

typedef Service *(*ModFindService)(const char *name);

typedef struct {
    uint32_t version;  // MOD_API_VERSION
    uint32_t size;     // of this table
    // A new service or object: handler answers its requests
    Service *(*service_new)(const char *name, ServiceHandler handler, void *state);
    // The runtime's own service of this name
    Service *(*service_lookup)(const char *name);
    // A new event and its two handles; the mod may set signaled itself before the game has seen it
    KEvent *(*event_pair)(uint32_t *writable, uint32_t *readable);
    // Not 0: the game is being stopped, waits must end
    const volatile int *stopping;
    // Asked first for every service the game opens: NULL leaves it to the runtime
    void (*set_find_service)(ModFindService find);
} ModApi;

typedef const char *(*ModStart)(const ModApi *api);

void mod_load(void);                        // (main.c, once)
Service *mod_find_service(const char *name);  // (ipc.c)
