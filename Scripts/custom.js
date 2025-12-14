/**
 * Book Management System - Custom JavaScript
 * Implements interactive features for the website
 */

$(document).ready(function () {
    console.log("Book Management System initialized");

    // ===== AUTO-COMPLETE SEARCH =====
    setupAutoComplete();

    // ===== RATING SYSTEM ENHANCEMENT =====
    setupRatingSystem();

    // ===== FORM VALIDATION ENHANCEMENT =====
    setupFormValidation();

    // ===== SORTING INDICATORS =====
    setupSortingIndicators();
});

/**
 * Sets up auto-complete for search box
 */
function setupAutoComplete() {
    var searchBox = $('input[name="searchString"]');

    if (searchBox.length > 0) {
        searchBox.autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '/Books/QuickSearch',
                    type: 'GET',
                    data: { term: request.term },
                    success: function (data) {
                        response($.map(data, function (item) {
                            return {
                                label: item.label,
                                value: item.label,
                                id: item.value
                            };
                        }));
                    }
                });
            },
            minLength: 2,
            select: function (event, ui) {
                // Redirect to book details when selected
                window.location.href = '/Books/Details/' + ui.item.id;
            }
        });
    }
}

/**
 * Enhances the rating display with interactive features
 */
function setupRatingSystem() {
    // Make stars clickable in forms
    $('.star-rating .star').click(function () {
        var rating = $(this).data('rating');
        var container = $(this).closest('.star-rating');

        // Update hidden input
        container.find('input[type="hidden"]').val(rating);

        // Update star display
        container.find('.star').each(function (index) {
            if (index < rating) {
                $(this).addClass('filled');
            } else {
                $(this).removeClass('filled');
            }
        });
    });
}

/**
 * Adds custom form validation
 */
function setupFormValidation() {
    // ISBN format validation
    $.validator.addMethod('isbnFormat', function (value, element) {
        // Simple ISBN validation (10 or 13 digits)
        return this.optional(element) || /^\d{10}(\d{3})?$/.test(value);
    }, 'Please enter a valid ISBN (10 or 13 digits)');

    // Publication year validation
    $.validator.addMethod('validYear', function (value, element) {
        var year = parseInt(value);
        var currentYear = new Date().getFullYear();
        return this.optional(element) || (year >= 1000 && year <= currentYear + 5);
    }, 'Please enter a valid publication year');
});

/**
 * Adds visual indicators for sorting
 */
function setupSortingIndicators() {
    var sortOrder = getParameterByName('sortOrder');

    if (sortOrder) {
        var sortDropdown = $('select[name="sortOrder"]');
        if (sortDropdown.length > 0) {
            sortDropdown.val(sortOrder);
        }
    }
}

/**
 * Helper function to get URL parameters
 */
function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, '\\$&');
    var regex = new RegExp('[?&]' + name + '(=([^&#]*)|&|#|$)'),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, ' '));
}

/**
 * AJAX function to load books without page refresh
 */
function loadBooks(url) {
    $.ajax({
        url: url,
        type: 'GET',
        success: function (data) {
            $('#books-container').html(data);
            setupRatingSystem(); // Re-initialize for new content
        },
        error: function () {
            alert('Error loading books. Please try again.');
        }
    });
}

/**
 * Confirm deletion with custom dialog
 */
function confirmDelete(bookTitle, deleteUrl) {
    if (confirm('Are you sure you want to delete "' + bookTitle + '"? This action cannot be undone.')) {
        window.location.href = deleteUrl;
    }
    return false;
}

/**
 * Toggle between grid and list view
 */
function toggleView() {
    $('.books-grid').toggleClass('list-view');
    var isListView = $('.books-grid').hasClass('list-view');
    localStorage.setItem('bookViewMode', isListView ? 'list' : 'grid');
}

// Load saved view preference
$(document).ready(function () {
    var savedView = localStorage.getItem('bookViewMode');
    if (savedView === 'list') {
        $('.books-grid').addClass('list-view');
    }
});