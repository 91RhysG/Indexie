# Indexie

## Overview

### Concept

Indexie provides a solution for managing a personal library across devices where those devices may be locked down (no installs, no admin access) and may have low-speed or intermittent internet.

This drives an offline-first, portable design. Synchronisation is primarily handled by the user’s storage provider (e.g., OneDrive / Google Drive / Dropbox). Indexie must therefore be tolerant of out-of-sync state and support conflict-aware reconciliation.

Indexie is a companion to a personal library, not the library itself. It should be capable of being pointed at a root folder containing content and extracting information based on that structure.

---

## Hard Constraints

1. **Portable**

   * Must run from a folder and not be installed.
   * Must not require administrator privileges or system configuration outside of optional user preferences.

2. **User-controlled storage**

   * The application must only read files by default.
   * The application should retain the original locations of files.
   * All file paths and references must be relative to (or resolvable from) the library root.

3. **State management**

   * Application state is stored locally in a **JSON** file to facilitate syncing across devices through the storage provider.
   * State includes:

     * Library index
     * Metadata
     * Reading progress
     * User-defined organisation (tags, collections, etc.)
   * State files are designed to be:

     * Human-readable
     * Versionable
     * Sync-friendly

4. **Cross-device syncing**

   * Syncing across devices is handled externally through:

     * OneDrive
     * Google Drive
     * Dropbox
     * Other file-sync providers

5. **Offline-first**

   * All functionality must be available offline, with exceptions only where files must be retrieved from the storage provider.
   * Optional integrations must fail gracefully when offline.

6. **Open source**

   * Project is open source first and foremost.
   * No proprietary formats for core data.
   * Designed to be forkable and extendable by the community.

---

## Use Cases

* Personal libraries spanning multiple devices.
* Reading on a phone or tablet, then continuing on a desktop or laptop.
* Accessing a library on locked-down devices for work or school.
* Managing mixed media libraries such as traditional novels, manga, comics, and audiobooks.

---

## Target Features

### Library Indexing

* Scan user-defined folders.
* Detect supported formats.
* Build and maintain a persistent index.
* Incremental updates when files change.

### Metadata Management

* Title, author, series, volume.
* Language and format.
* Cover images (embedded or external).
* User-editable metadata overrides.

### Organisation

* Series grouping.
* Tags and collections.
* Sorting and filtering views.

### State Tracking While Reading

* Per-file reading progress.
* Last-read position.
* Bookmarking.
* Completed and in-progress status.
* Sync-safe state persistence.

### Rendering and Reading

* Built-in reader.
* Responsive layouts for different screen sizes.
* Multiple navigation formats (page direction, spreads).

### Portability

* Single-folder distribution.
* Configurable relative paths.
* Minimal external dependencies.
