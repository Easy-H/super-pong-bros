mergeInto(LibraryManager.library, {
    FirebaseRankingToken: function(receiverValue) {
        var receiver = UTF8ToString(receiverValue);
        Promise.resolve().then(function() {
            var auth = firebase.auth();
            if (!window.superPongAuth) {
                window.superPongAuth = new Promise(function(resolve, reject) {
                    var stop = auth.onAuthStateChanged(function(user) {
                        stop();
                        if (user) resolve(user);
                        else auth.signInAnonymously().then(function(result) { resolve(result.user); }, reject);
                    }, reject);
                }).catch(function(error) {
                    window.superPongAuth = null;
                    throw error;
                });
            }

            return window.superPongAuth;
        }).then(function(user) {
            return user.getIdToken();
        }).then(function(token) {
            window.unityInstance.SendMessage(receiver, "OnRankingToken", token);
        }).catch(function() {
            window.unityInstance.SendMessage(receiver, "OnRankingToken", "");
        });
    },
    FirebaseDefaultKeyGet: function(pathJson) {
        var parsedPath = JSON.parse(UTF8ToString(pathJson));
        
        var docRef = firebase.database().ref(parsedPath.join('/'));
        
        var ret = docRef.push().key;
        
        var bufferSize = lengthBytesUTF8(ret) + 1;
        var buffer = _malloc(bufferSize);
        stringToUTF8(ret, buffer, bufferSize);
        return buffer;
    },
    FirebaseAddRecord: function(pathJson, recordJson, idx) {

        var parsedPath = JSON.parse(UTF8ToString(pathJson));
        
        var docRef = firebase.database().ref(parsedPath.join('/'));
        
        var up = {};
        
        var parsedIdx = UTF8ToString(idx);
        up[parsedIdx] = JSON.parse(UTF8ToString(recordJson));

        docRef.update(up)
        .then(() => {
            console.log("Document successfully written!");
        })
        .catch((error) => {
            console.error("Error writing document: ", error);
        });

    },
    FirebaseUpdateRecord: function(pathJson, updateJson){

        var parsedPath = JSON.parse(UTF8ToString(pathJson));
        
        var docRef = firebase.database().ref(parsedPath.join('/'));
        
        var updates = JSON.parse(UTF8ToString(updateJson));

        docRef.update(updates)
        .then(() => {
            console.log("Document successfully updated!");
        })
        .catch((error) => {
            console.error("Error writing document: ", error);
        });

    },
    FirebaseGetAllRecord: function(pathJson, objectName, callback, fallback) {
        
        var parsedObjectName = UTF8ToString(objectName);
        var parsedCallback = UTF8ToString(callback);
        var parsedFallback = UTF8ToString(fallback);
        
        var parsedPath = JSON.parse(UTF8ToString(pathJson));
        
        var docRef = firebase.database().ref(parsedPath.join('/'));
        
        docRef.get().then((snapshot) => {
            window.unityInstance.SendMessage(parsedObjectName, parsedCallback, JSON.stringify(snapshot.toJSON() || {}));
        }).catch((error) => {
            window.unityInstance.SendMessage(parsedObjectName, parsedFallback, error.message);
        });

    },
    FirebaseDeleteRecordAt: function(pathJson, idx) {

        var parsedPath = JSON.parse(UTF8ToString(pathJson));
        
        var docRef = firebase.database().ref(parsedPath.join('/'));

        var parsedIdx = JSON.parse(UTF8ToString(idx));
        var updates = {};
        updates[parsedIdx] = null;

        docRef.update(updates)
        .then(() => {
            console.log("Document successfully updated!");
        })
        .catch((error) => {
            console.error("Error writing document: ", error);
        });

    }
 });