mergeInto(LibraryManager.library, {
  SurvivalState: function (ended, kills, wave, best) {
    window.dispatchEvent(new CustomEvent("survival-state", {
      detail: { ended: !!ended, kills: kills, wave: wave, best: best }
    }));
  }
});
