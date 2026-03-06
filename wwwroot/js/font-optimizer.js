/**
 * Font Optimizer - Removes duplicate Google Fonts links
 * This script removes duplicate Google Fonts links to improve performance
 */
(function() {
    'use strict';
    
    // Wait for DOM to be ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', removeDuplicateFonts);
    } else {
        removeDuplicateFonts();
    }
    
    function removeDuplicateFonts() {
        // Find all Google Fonts links
        const fontLinks = document.querySelectorAll('link[href*="fonts.googleapis.com"]');
        const seenUrls = new Set();
        
        fontLinks.forEach(link => {
            const href = link.getAttribute('href');
            
            // If we've already seen this URL, remove the duplicate
            if (seenUrls.has(href)) {
                link.remove();
                console.log('Removed duplicate Google Font link:', href);
            } else {
                seenUrls.add(href);
            }
        });
        
        // Also remove any @import statements in style tags that reference Google Fonts
        const styleTags = document.querySelectorAll('style');
        styleTags.forEach(style => {
            if (style.textContent.includes('fonts.googleapis.com')) {
                const lines = style.textContent.split('\n');
                const filteredLines = lines.filter(line => 
                    !line.includes('@import') || !line.includes('fonts.googleapis.com')
                );
                
                if (filteredLines.length !== lines.length) {
                    style.textContent = filteredLines.join('\n');
                    console.log('Cleaned Google Font imports from style tag');
                }
            }
        });
    }
})();