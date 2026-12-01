console.log("loaded DeleteScript");
document.addEventListener("click", function (event) {
    const button = event.target.closest(".remove-btn, .OldImage");
    console.log("clicked");
    if (!button) return;
    console.log("pressed delete");

    const imageName = button.dataset.imageName;
    const deleteInput = document.getElementById("imagesToDelete");

    if (!imageName || !deleteInput) return;

    // Get the image names already marked for deletion.
    let images = deleteInput.value
        ? deleteInput.value.split(",")
        : [];

    // Prevent adding the same image more than once.
    if (!images.includes(imageName)) {
        images.push(imageName);
        deleteInput.value = images.join(",");
    }

    // Hide the image without submitting the form.
    const imageWrapper = button.closest(".image-wrapper");

    if (imageWrapper) {
        imageWrapper.style.display = "none";

        // Uncheck both radio buttons inside this wrapper. 
        const radioButtons = imageWrapper.querySelectorAll( 'input[type="radio"]' ); 
        radioButtons.forEach(function (radio) { radio.checked = false; });
    }

    console.log("Images marked for deletion:", images);
});
