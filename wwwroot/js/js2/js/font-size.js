

//document.addEventListener("DOMContentLoaded", function () {
//    let currentFontSize = parseInt(localStorage.getItem("fontSize")) || 100;
//    document.documentElement.style.fontSize = currentFontSize + "%";

//    const decreaseBtn = document.getElementById("decreaseFont");
//    const normalBtn = document.getElementById("normalFont");
//    const increaseBtn = document.getElementById("increaseFont");

//    if (decreaseBtn) {
//        decreaseBtn.addEventListener("click", () => {
//            if (currentFontSize > 5) {
//                currentFontSize -= 10;
//                document.documentElement.style.fontSize = currentFontSize + "%";
//                localStorage.setItem("fontSize", currentFontSize);
//            }
//        });
//    }

//    if (normalBtn) {
//        normalBtn.addEventListener("click", () => {
//            currentFontSize = 100;
//            document.documentElement.style.fontSize = currentFontSize + "%";
//            localStorage.setItem("fontSize", currentFontSize);
//        });
//    }

//    if (increaseBtn) {
//        increaseBtn.addEventListener("click", () => {
//            if (currentFontSize < 200) {
//                currentFontSize += 10;
//                document.documentElement.style.fontSize = currentFontSize + "%";
//                localStorage.setItem("fontSize", currentFontSize);
//            }
//        });
//    }


//});

document.addEventListener("DOMContentLoaded", function () {
    let currentFontSize = parseInt(localStorage.getItem("fontSize")) || 100;

    // Apply persisted value to CSS variable
    document.documentElement.style.setProperty("--font-scale", (currentFontSize / 100).toString());

    const decreaseBtn = document.getElementById("decreaseFont");
    const normalBtn = document.getElementById("normalFont");
    const increaseBtn = document.getElementById("increaseFont");

    const apply = () => {
        document.documentElement.style.setProperty("--font-scale", (currentFontSize / 100).toString());
        localStorage.setItem("fontSize", currentFontSize);
    };

    decreaseBtn?.addEventListener("click", () => {
        if (currentFontSize > 50) { // floor at 50% to stay readable
            currentFontSize -= 10;
            apply();
        }
    });

    normalBtn?.addEventListener("click", () => {
        currentFontSize = 100;
        apply();
    });

    increaseBtn?.addEventListener("click", () => {
        if (currentFontSize < 200) {
            currentFontSize += 10;
            apply();
        }
    });

    
});




//console.log("✅ font-size.js loaded successfully");

