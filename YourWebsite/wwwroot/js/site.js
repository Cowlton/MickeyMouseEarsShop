// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function toggleNewProduct() {
    const link = document.getElementById('newProductLink');
    link.style.display = link.style.display === 'inline' ? 'none' : 'inline';
}

// preview image upload

const fileInput = document.getElementById("imageFiles");
const preview = document.getElementById("preview");

fileInput.addEventListener("change", function () {
    const file = this.files[0];
    if (!file){
        return;
    }
   
    preview.src = URL.createObjectURL(file);
    preview.style.display = "block";
});

const imageInput = document.getElementById('imageFiles');
const gallery = document.getElementById('gallery');
const uploadForm = document.getElementById('uploadForm');

let selectedFiles = [];
let imageMeta = new Map(); // Store metadata: { file: { primary: false, secondary: false } }

// Show selected images in gallery
imageInput.addEventListener('change', (event) => {
    const files = Array.from(event.target.files);

    files.forEach(file => {
        if (!file.type.startsWith('image/')) {
            alert(`"${file.name}" is not an image.`);
            return;
        }
        selectedFiles.push(file);
        imageMeta.set(file, { primary: false, secondary: false });
        addImageToGallery(file);
    });

    imageInput.value = ''; // reset so same file can be reselected
});

// Add image preview with remove button and checkboxes
function addImageToGallery(file) {
    const reader = new FileReader();
    reader.onload = (e) => {
        const wrapper = document.createElement('div');
        wrapper.classList.add('image-wrapper');

        const img = document.createElement('img');
        img.src = e.target.result;
        img.alt = file.name;

        const removeBtn = document.createElement('button');
        removeBtn.classList.add('remove-btn');
        removeBtn.classList.add('IntBtn');
        removeBtn.innerHTML = '&times;';
        removeBtn.title = 'Remove image';
        removeBtn.addEventListener('click', () => {
            selectedFiles = selectedFiles.filter(f => f !== file);
            imageMeta.delete(file);
            wrapper.remove();
        });

        // Checkboxes container
        const checkboxContainer = document.createElement('div');
        checkboxContainer.classList.add('checkboxes');

        // Primary checkbox (only one allowed)
        const primaryLabel = document.createElement('label');
        const primaryCheckbox = document.createElement('input');
        primaryCheckbox.type = 'checkbox';
        primaryCheckbox.classList.add('primaryBox');
        primaryCheckbox.setAttribute('data-type', 'primary');
        primaryCheckbox.addEventListener('change', () => {
            if (primaryCheckbox.checked) {
                // Uncheck all other primary checkboxes
                document.querySelectorAll('.checkboxes input[data-type="primary"]').forEach(cb => {
                    if (cb !== primaryCheckbox) cb.checked = false;
                });
                // Update metadata
                imageMeta.forEach(meta => meta.primary = false);
                imageMeta.get(file).primary = true;
            } else {
                imageMeta.get(file).primary = false;
            }
        });
        primaryLabel.appendChild(primaryCheckbox);
        primaryLabel.appendChild(document.createTextNode(' Primary'));

        // Secondary checkbox (only one allowed)
        const secondaryLabel = document.createElement('label');
        const secondaryCheckbox = document.createElement('input');
        secondaryCheckbox.type = 'checkbox';
        secondaryCheckbox.classList.add('secondaryBox');
        secondaryCheckbox.setAttribute('data-type', 'secondary');
        secondaryCheckbox.addEventListener('change', () => {
            if (secondaryCheckbox.checked) {
                // Uncheck all other secondary checkboxes
                document.querySelectorAll('.checkboxes input[data-type="secondary"]').forEach(cb => {
                    if (cb !== secondaryCheckbox) cb.checked = false;
                });
                // Update metadata
                imageMeta.forEach(meta => meta.secondary = false);
                imageMeta.get(file).secondary = true;
            } else {
                imageMeta.get(file).secondary = false;
            }
        });
        secondaryLabel.appendChild(secondaryCheckbox);
        secondaryLabel.appendChild(document.createTextNode(' Secondary'));

        checkboxContainer.appendChild(primaryLabel);
        checkboxContainer.appendChild(secondaryLabel);

        wrapper.appendChild(img);
        wrapper.appendChild(removeBtn);
        wrapper.appendChild(checkboxContainer);
        gallery.appendChild(wrapper);
    };
    reader.readAsDataURL(file);
}

// Handle upload - intercept form submit to send gallery files
document.getElementById('uploadForm')?.addEventListener('submit', function(e) {
    e.preventDefault();

    const formData = new FormData(this);

    // Clear empty file entries from the cleared input
    formData.delete('imageFiles');

    // Add all gallery files so server receives them
    selectedFiles.forEach(file => {
        formData.append('imageFiles', file);
    });

    // Add metadata for primary/secondary checkboxes
    selectedFiles.forEach(file => {
        const meta = imageMeta.get(file);
        if (meta) {
            formData.append(`meta[${file.name}][primary]`, meta.primary ? 'true' : 'false');
            formData.append(`meta[${file.name}][secondary]`, meta.secondary ? 'true' : 'false');
        }
    });

    // Submit via fetch, follow redirect to Index
    fetch(this.action, {
        method: 'POST',
        body: formData,
        redirect: 'follow'
    }).then(response => {
        if (response.redirected) {
            window.location.href = response.url;
        } else {
            window.location.href = '/Product/Index';
        }
    }).catch(error => {
        console.error('Upload failed:', error);
    });
});