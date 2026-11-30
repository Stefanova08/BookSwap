document.addEventListener('click', async function (e) {
    const button = e.target.closest('.favorite-btn');
    if (!button) {
        return;
    }

    const bookId = button.dataset.bookId;
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');

    button.disabled = true;

    try {
        const response = await fetch('/Favorites/Toggle', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': tokenInput ? tokenInput.value : ''
            },
            body: 'bookId=' + encodeURIComponent(bookId)
        });

        if (!response.ok) {
            alert('Something went wrong. Please try again.');
            return;
        }

        const data = await response.json();

        button.querySelector('.favorite-icon').textContent = data.isFavorite ? '♥' : '♡';
        button.title = data.isFavorite ? 'Remove from favorites' : 'Add to favorites';

        // On the "My Favorites" page remove the card when the book is no longer a favorite
        const card = button.closest('.favorite-card');
        if (card && !data.isFavorite) {
            card.remove();
        }
    } catch {
        alert('Something went wrong. Please try again.');
    } finally {
        button.disabled = false;
    }
});
