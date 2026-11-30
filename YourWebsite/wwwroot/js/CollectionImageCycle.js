
console.log("CollectionImageCycle.js loaded");

document.querySelectorAll(".categoryCard").forEach(category => {
    
   // Get only the images belonging to this category
    let bgImgs = category.querySelectorAll(".bg-imgs img");

    // No need to cycle if there is only one image
    if (bgImgs.length <= 1) return;

    let curImg = 0;
    console.log("Creating interval");

    setInterval(() => {
        
        console.log(curImg);

        // Hide the previous image
        bgImgs[curImg].style.opacity = 0;

        // Move to the next image
        curImg++;

        // Return to the first image if we reach the end
        if (curImg >= bgImgs.length) {
            curImg = 0;
        }

        // Show the current image
        bgImgs[curImg].style.opacity = 1;

    }, 2500);

});
