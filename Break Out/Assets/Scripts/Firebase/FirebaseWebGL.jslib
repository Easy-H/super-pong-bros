mergeInto(LibraryManager.library, {
    FirebaseSubmitBestScore: function(seasonValue, displayNameValue, score, receiverValue) {
        var season = UTF8ToString(seasonValue);
        var displayName = UTF8ToString(displayNameValue);
        var receiver = UTF8ToString(receiverValue);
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

        window.superPongAuth.then(function(user) {
            var path = "SeasonLeaders/" + season + "/" + user.uid;
            return firebase.database().ref(path).transaction(function(current) {
                return {
                    userId: user.uid,
                    score: Math.max(current && current.score || 0, score),
                    displayName: displayName
                };
            }, undefined, false);
        }).then(function() {
            window.unityInstance.SendMessage(receiver, "OnBestScoreSubmitted");
        }).catch(function(error) {
            console.warn("Score submission failed:", error.message);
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