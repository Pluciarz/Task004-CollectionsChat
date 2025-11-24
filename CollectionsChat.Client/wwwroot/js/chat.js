window.chatEditor = {
    execCommand: function (command) {
        // prosty wrapper na document.execCommand dla przycisków edytora
        document.execCommand(command, false, null);
    },
    getHtml: function (element) {
        return element.innerHTML;
    },
    setHtml: function (element, value) {
        element.innerHTML = value || "";
    },
    scrollToBottom: function (element) {
        if (!element) return;
        element.scrollTop = element.scrollHeight;
    }
};
