// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


// For News Block
document.addEventListener("DOMContentLoaded", function () {
    // Get all news updates
    const newsUpdates = document.querySelectorAll('.news-update');

    // Check if there are any news updates
    if (newsUpdates.length === 0) {
        console.warn("No news updates found.");
        return; // Exit early if no news updates are found
    }

    // Cycling through the news articles every 3 seconds
    let currentIndex = 0;
    const totalNews = newsUpdates.length;

    // Initially show the first article
    newsUpdates[currentIndex].classList.add('show');

    setInterval(function () {
        // Remove the 'show' class from the current article
        newsUpdates[currentIndex].classList.remove('show');

        // Move to the next article (cycle back to the first if at the end)
        currentIndex = (currentIndex + 1) % totalNews;

        // Add the 'show' class to the next article
        newsUpdates[currentIndex].classList.add('show');
    }, 3000); // Change article every 3 seconds

    // Get all comment forms and add event listeners
    document.querySelectorAll('.comment-form').forEach(form => {
        form.addEventListener('submit', function (event) {
            event.preventDefault(); // Prevent form submission

            // Get the comment text
            let commentText = form.querySelector('.comment-input').value;
            if (commentText.trim() !== '') {
                // Create new comment element
                let newComment = document.createElement('div');
                newComment.classList.add('comment');
                newComment.innerText = commentText;

                // Append new comment to the comment list
                form.closest('.news-update').querySelector('.comment-list').appendChild(newComment);

                // Clear the input field
                form.querySelector('.comment-input').value = '';
            }
        });
    });
});

// For News Block