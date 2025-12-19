window.ListenToSpeech = (dotNetHelper) => {
    var SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
    if (!SpeechRecognition) {
        alert("Sajnos ez a böngészõ nem támogatja a hangfelismerést.");
        return;
    }

    var recognition = new SpeechRecognition();
    recognition.lang = 'hu-HU'; 
    recognition.interimResults = false; 

    recognition.onstart = function () {
        console.log("Hangfelismerés indult...");
    };

    recognition.onresult = function (event) {
        var transcript = event.results[0][0].transcript;
        dotNetHelper.invokeMethodAsync('ReceiveDictation', transcript);
    };

    recognition.onerror = function (event) {
        console.error("Hiba történt: " + event.error);
    };

    recognition.start();
};