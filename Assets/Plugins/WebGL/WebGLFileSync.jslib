// Unity's WebGL player keeps Application.persistentDataPath in memory and only
// copies it to the browser's IndexedDB when asked. DataManager calls this after
// every save so progress survives a page reload.
mergeInto(LibraryManager.library, {
  WebGLSyncFiles: function () {
    FS.syncfs(false, function (err) {
      if (err) {
        console.warn("Cousin Jimmy: could not write the save to browser storage", err);
      }
    });
  }
});
