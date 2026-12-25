// The comics of the web page, see Assets/WebGLTemplates/CousinJimmy/comic.js.
// On a page without them there is nothing to wait for.
mergeInto(LibraryManager.library, {
  ComicPrepare: function (name) {
    if (window.JimmyComic) window.JimmyComic.prepare(UTF8ToString(name));
  },
  ComicPlay: function (name) {
    if (window.JimmyComic) window.JimmyComic.play(UTF8ToString(name));
  },
  ComicIsDone: function () {
    return !window.JimmyComic || window.JimmyComic.isDone() ? 1 : 0;
  }
});
