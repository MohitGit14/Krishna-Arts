// Site.js - Krishna Arts Saree Boutique Premium Interactions
document.addEventListener('DOMContentLoaded', () => {
    
    // 8. Gold Shine Animation for Buttons
    const goldButtons = document.querySelectorAll('.btn-rajwadi-gold');
    goldButtons.forEach(btn => {
        btn.addEventListener('mouseenter', () => {
            if (typeof gsap !== 'undefined') {
                gsap.to(btn, { duration: 0.5, boxShadow: "0 10px 30px rgba(212, 175, 55, 0.6)", ease: "power2.out" });
            }
        });
        btn.addEventListener('mouseleave', () => {
            if (typeof gsap !== 'undefined') {
                gsap.to(btn, { duration: 0.5, boxShadow: "0 5px 15px rgba(212, 175, 55, 0.3)", ease: "power2.out" });
            }
        });
    });

    
    // 1. Initialize AOS (Animate on Scroll)
    if (typeof AOS !== 'undefined') {
        AOS.init({
            duration: 1000,
            easing: 'cubic-bezier(0.165, 0.84, 0.44, 1)',
            once: true,
            offset: 100
        });
    }

    // 2. Swiper Hero Slider Initialization
    if (typeof Swiper !== 'undefined' && document.querySelector('.hero-swiper')) {
        const heroSwiper = new Swiper('.hero-swiper', {
            loop: true,
            speed: 1200,
            autoplay: {
                delay: 6000,
                disableOnInteraction: false,
            },
            effect: 'slide',
            pagination: {
                el: '.swiper-pagination',
                clickable: true,
            },
            navigation: {
                nextEl: '.swiper-button-next',
                prevEl: '.swiper-button-prev',
            },
            on: {
                init: function() { animateHeroSlide(this); },
                slideChangeTransitionStart: function() { animateHeroSlide(this); }
            }
        });
    }

    // 3. GSAP Hero Content Animations
    function animateHeroSlide(swiper) {
        if (!swiper || !swiper.slides) return;
        const activeSlide = swiper.slides[swiper.activeIndex];
        if (!activeSlide) return;

        const title = activeSlide.querySelector('.rajwadi-heading');
        const contentContainer = activeSlide.querySelector('.hero-content');
        const contentChildren = activeSlide.querySelectorAll('.hero-content > *');

        if (contentContainer) {
            // Ensure container is visible before starting stagged animation
            gsap.set(contentContainer, { opacity: 1, y: 0 });
        }

        if (title) {
            gsap.fromTo(title, 
                { opacity: 0, y: 40 }, 
                { opacity: 1, y: 0, duration: 1.2, ease: "power3.out", delay: 0.2 }
            );
        }
        
        if (contentChildren.length > 0) {
            // Target description and buttons
            const targets = Array.from(contentChildren).filter(el => !el.classList.contains('rajwadi-heading') && !el.classList.contains('rajwadi-divider'));
            if (targets.length > 0) {
                gsap.fromTo(targets, 
                    { opacity: 0, y: 20 }, 
                    { opacity: 1, y: 0, duration: 0.8, stagger: 0.1, ease: "power2.out", delay: 0.5 }
                );
            }
        }
    }

    // 4. Sticky Header & Filter Scroll Logic
    const navbar = document.querySelector('.category-nav-row');
    const stickyFilter = document.getElementById('stickyHeaderFilter');
    const shopHeader = document.querySelector('.shop-header-row'); // Detect product listing context
    
    if (navbar) {
        window.addEventListener('scroll', () => {
            const scrollPos = window.scrollY;
            
            // Header Shadow
            if (scrollPos > 50) {
                navbar.classList.add('shadow-lg');
            } else {
                navbar.classList.remove('shadow-lg');
            }

            // Sticky Filter Reveal (Only on product/collection pages)
            if (stickyFilter && shopHeader) {
                const headerBottom = shopHeader.offsetTop + shopHeader.offsetHeight;
                if (scrollPos > headerBottom) {
                    stickyFilter.classList.add('sticky-filter-visible');
                    stickyFilter.classList.remove('d-none');
                } else {
                    stickyFilter.classList.remove('sticky-filter-visible');
                    stickyFilter.classList.add('d-none');
                }
            }
        });
    }

    // 5. Deluxe Search Overlay Logic
    const searchInput = document.getElementById('dynamicSearch');
    const searchOverlay = document.getElementById('searchOverlay');
    const overlaySearchInput = document.getElementById('overlaySearchInput');
    const closeSearchOverlay = document.getElementById('closeSearchOverlay');
    const submitOverlaySearch = document.getElementById('submitOverlaySearch');

    if (searchInput && searchOverlay) {
        // Open Overlay
        searchInput.addEventListener('mousedown', (e) => {
            e.preventDefault(); // Prevent focus on the small input
            openSearch();
        });

        // Trigger on focus as well for keyboard users
        searchInput.addEventListener('focus', (e) => {
            e.preventDefault();
            openSearch();
        });

        function openSearch() {
            searchOverlay.classList.remove('d-none');
            document.body.classList.add('search-overlay-active');
            setTimeout(() => overlaySearchInput.focus(), 100);
            renderRecentlyViewed();
            
            // GSAP Entrance
            if (typeof gsap !== 'undefined') {
                gsap.from(".search-overlay-content", { duration: 0.6, y: -30, opacity: 0, ease: "power4.out" });
                gsap.from(".trending-chip", { duration: 0.5, opacity: 0, y: 10, stagger: 0.05, delay: 0.2 });
            }
        }

        function closeSearch() {
            if (typeof gsap !== 'undefined') {
                gsap.to(".search-overlay-content", { 
                    duration: 0.4, 
                    y: -20, 
                    opacity: 0, 
                    ease: "power2.in",
                    onComplete: () => {
                        searchOverlay.classList.add('d-none');
                        document.body.classList.remove('search-overlay-active');
                        gsap.set(".search-overlay-content", { y: 0, opacity: 1 });
                    }
                });
            } else {
                searchOverlay.classList.add('d-none');
                document.body.classList.remove('search-overlay-active');
            }
        }

        closeSearchOverlay?.addEventListener('click', closeSearch);

        // Handle ESC key
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && !searchOverlay.classList.contains('d-none')) {
                closeSearch();
            }
        });

        // Search Submission (Updated to stay on page/trigger live results)
        const handleSubmit = () => {
            const query = overlaySearchInput.value.trim();
            if (query.length >= 2) {
                // Trigger the input event manually to refresh live results if needed
                overlaySearchInput.dispatchEvent(new Event('input'));
            }
        };

        overlaySearchInput?.addEventListener('keypress', (e) => {
            if (e.key === 'Enter') {
                e.preventDefault();
                handleSubmit();
            }
        });

        submitOverlaySearch?.addEventListener('click', (e) => {
            e.preventDefault();
            handleSubmit();
        });

        // 5.1 Real-time suggestions logic (Keep existing)
        let debounceTimer;
        // ... (Keep existing listener but add it back with the new logic if needed, or merge)

        // 5.2 Live Product Results logic
        let liveSearchTimer;
        overlaySearchInput?.addEventListener('input', (e) => {
            clearTimeout(liveSearchTimer);
            clearTimeout(debounceTimer); // Stop suggestion timer too
            
            const query = e.target.value.trim();
            const suggestionsBox = document.getElementById('searchSuggestions');
            const defaultContent = document.getElementById('defaultSearchContent');
            const liveContent = document.getElementById('liveResultsContent');
            const liveGrid = document.getElementById('liveResultsGrid');
            const liveCount = document.getElementById('liveResultsCount');

            if (query.length < 2) {
                suggestionsBox?.classList.add('d-none');
                defaultContent?.classList.remove('d-none');
                liveContent?.classList.add('d-none');
                return;
            }

            // Trigger Category Suggestions (Simultaneous)
            debounceTimer = setTimeout(() => {
                $.get('/product/GetSearchSuggestions', { query: query }, function(res) {
                    const suggestionsList = suggestionsBox?.querySelector('.suggestions-list');
                    if (res && res.length > 0 && suggestionsList) {
                        suggestionsBox.classList.remove('d-none');
                        suggestionsList.innerHTML = res.map(item => `
                            <a href="${item.url}" class="suggestion-item text-decoration-none">
                                <div class="d-flex align-items-center">
                                    <img src="${item.image}" class="suggestion-thumb" onerror="this.src='/images/SAPP01AB6314_11.jpg'">
                                    <div class="suggestion-info">
                                        <div class="suggestion-name">${item.name}</div>
                                    </div>
                                </div>
                                <span class="suggestion-type">${item.type}</span>
                            </a>
                        `).join('');
                    } else {
                        suggestionsBox?.classList.add('d-none');
                    }
                });
            }, 200);

            // Trigger Live Product Results (Main Content)
            liveSearchTimer = setTimeout(() => {
                $.get('/product/GetLiveSearchResults', { query: query }, function(res) {
                    if (res && res.length > 0 && liveGrid) {
                        defaultContent?.classList.add('d-none');
                        liveContent?.classList.remove('d-none');
                        liveCount.innerText = `${res.length} Products Found`;
                        
                        liveGrid.innerHTML = res.map(p => `
                            <div class="col">
                                <div class="search-prod-card shadow-sm h-100 border rounded p-2">
                                    <a href="/product/Details/${p.id}" class="text-decoration-none">
                                        <div class="search-prod-img mb-2 rounded overflow-hidden" style="height: 180px;">
                                            <img src="${p.image}" alt="${p.name}" class="w-100 h-100 object-fit-cover"
                                                 onerror="this.src='/images/SAPP01AB6314_11.jpg'">
                                        </div>
                                        <h6 class="text-dark small mb-1 text-truncate fw-bold">${p.name}</h6>
                                        <div class="d-flex align-items-center gap-1">
                                            <span class="fw-bold text-maroon small">₹ ${p.price}</span>
                                        </div>
                                    </a>
                                </div>
                            </div>
                        `).join('');
                    } else if (res && res.length === 0) {
                        // Could show 'No products found' message here
                        liveGrid.innerHTML = '<div class="col-12 text-center py-5 text-muted">No products found matching your search.</div>';
                        liveCount.innerText = '0 Results Found';
                    }
                });
            }, 350);
        });

        // Hide suggestions on click outside
        document.addEventListener('mousedown', (e) => {
            if (!e.target.closest('#overlaySearchInput') && !e.target.closest('#searchSuggestions')) {
                document.getElementById('searchSuggestions')?.classList.add('d-none');
            }
        });

        // Recently Viewed Logic
        function renderRecentlyViewed() {
            const recent = JSON.parse(localStorage.getItem('recentlyViewed') || '[]');
            const grid = document.getElementById('recentlyViewedGrid');
            const section = document.getElementById('recentlyViewedSection');
            
            if (recent.length > 0 && grid) {
                section.classList.remove('d-none');
                grid.innerHTML = recent.slice(0, 5).map(prod => `
                    <div class="col">
                        <div class="search-prod-card">
                            <a href="/product/Details/${prod.id}" class="text-decoration-none">
                                <div class="search-prod-img mb-2 rounded overflow-hidden shadow-sm border">
                                    <img src="${prod.image}" alt="${prod.name}" class="w-100 h-100 object-fit-cover" 
                                         onerror="this.src='/images/SAPP01AB6314_11.jpg'">
                                </div>
                                <h6 class="text-dark small mb-1 text-truncate" style="font-weight: 500;">${prod.name}</h6>
                                <div class="d-flex align-items-center gap-2">
                                    <span class="fw-bold text-dark small" style="color: var(--rajwadi-maroon) !important;">₹ ${prod.price}</span>
                                </div>
                            </a>
                        </div>
                    </div>
                `).join('');
            } else if (section) {
                section.classList.add('d-none');
            }
        }
    }

    // 6. GSAP Entrance Reveals for Premium Header
    if (typeof gsap !== 'undefined') {
        if (document.querySelector('.brand-logo-text')) {
            gsap.from(".brand-logo-text", { duration: 1.2, y: -20, opacity: 0, ease: "power4.out" });
        }
        if (document.querySelector('.nav-search-container')) {
            gsap.from(".nav-search-container", { duration: 1.2, scaleX: 0.9, opacity: 0, ease: "power4.out", delay: 0.2 });
        }
        if (document.querySelectorAll('.cat-nav-item').length > 0) {
            gsap.from(".cat-nav-item", { duration: 0.8, y: 10, opacity: 0, stagger: 0.08, ease: "power2.out", delay: 0.4 });
        }
    }

    // 7. Global Storefront AJAX (Cart & Wishlist) - Database Backed
    window.addToCartDb = function(productId) {
        const sizeSelector = document.getElementById('selectedSize');
        const selectedSize = sizeSelector?.value;
        const btn = document.getElementById('addToBagBtn');
        const btnText = btn?.querySelector('.btn-text');
        const spinner = btn?.querySelector('.spinner-border');

        // Only block if size selection is actually required (i.e. selector exists and is empty)
        if (sizeSelector && !selectedSize) {
            Swal.fire({
                title: 'Select Size',
                text: 'Please select a size before adding to your bag.',
                icon: 'warning',
                confirmButtonColor: '#7B181B'
            });
            return;
        }

        // Loading State
        if (btn) {
            btn.disabled = true;
            spinner?.classList.remove('d-none');
            if (btnText) btnText.textContent = 'ADDING...';
        }

        const quantity = parseInt(document.getElementById('pdp-qty-input')?.value) || 1;

        $.post('/product/AddToCart', { productId: productId, size: selectedSize || "Free Size", quantity: quantity }, function(res) {
            if (res.success) {
                Swal.fire({
                    title: 'Added to Bag!',
                    text: 'Masterpiece successfully added to your boutique bag.',
                    icon: 'success',
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000,
                    timerProgressBar: true
                });
                $('.cart-count-badge').text(res.cartCount);

                // Success State: Allow adding more
                if (btn) {
                    btn.disabled = false;
                    spinner?.classList.add('d-none');
                    if (btnText) btnText.textContent = 'ADD MORE';
                    setTimeout(() => {
                        if (btnText) btnText.textContent = 'ADD TO BAG';
                    }, 2000);
                }
            } else if (res.message === "Login Required") {
                // Reset State
                if (btn) {
                    btn.disabled = false;
                    spinner?.classList.add('d-none');
                    if (btnText) btnText.textContent = 'ADD TO BAG';
                }
                promptLogin();
            } else {
                // Handle other errors
                if (btn) {
                    btn.disabled = false;
                    spinner?.classList.add('d-none');
                    if (btnText) btnText.textContent = 'ADD TO BAG';
                }
                Swal.fire('Error', res.message || 'Something went wrong', 'error');
            }
        });
    };

    window.buyNowDb = function(productId) {
        const selectedSize = document.getElementById('selectedSize')?.value;
        if (!selectedSize) {
            Swal.fire({
                title: 'Select Size',
                text: 'Please select a size before proceeding to buy now.',
                icon: 'warning',
                confirmButtonColor: '#7B181B'
            });
            return;
        }

        const qtySelector = document.getElementById('pdp-quantity-selector');
        const buyNowBtn = document.getElementById('buyNowBtn');
        const quantity = parseInt(document.getElementById('pdp-qty-input')?.value) || 1;

        if (qtySelector && (qtySelector.style.display === 'none' || qtySelector.style.display === '')) {
            // Step 1: Reveal Quantity Selector
            qtySelector.style.display = 'block';
            if (typeof gsap !== 'undefined') {
                gsap.to(qtySelector, { duration: 0.5, opacity: 1, y: 0, ease: "power2.out" });
            } else {
                qtySelector.style.opacity = '1';
                qtySelector.style.transform = 'translateY(0)';
            }
            
            if (buyNowBtn) {
                buyNowBtn.innerHTML = 'CONFIRM & CHECKOUT';
                buyNowBtn.classList.remove('btn-maroon');
                buyNowBtn.classList.add('btn-dark'); // Elegant shift to confirmation state
            }
            return;
        }

        // Step 2: Proceed to Checkout
        $.post('/product/AddToCart', { productId: productId, size: selectedSize, quantity: quantity }, function(res) {
            if (res.success) {
                // Success: Direct to Checkout
                window.location.href = '/product/Checkout/Index';
            } else if (res.message === "Login Required") {
                promptLogin();
            } else {
                Swal.fire('Error', res.message || 'Something went wrong', 'error');
            }
        });
    };

    window.changePdpQty = function(delta) {
        const input = document.getElementById('pdp-qty-input');
        if (!input) return;
        let val = parseInt(input.value) + delta;
        const max = parseInt(input.getAttribute('max')) || 99;
        if (val < 1) val = 1;
        if (val > max) val = max;
        input.value = val;
        
        // Add subtle animation to input
        if (typeof gsap !== 'undefined') {
            gsap.fromTo(input, {scale: 1.1}, {scale: 1, duration: 0.2});
        }
    };

    window.selectSizeDb = function(element, size) {
        // Remove active class from all buttons
        document.querySelectorAll('.qv-size-btn').forEach(btn => btn.classList.remove('active'));
        
        // Add active class to clicked button
        element.classList.add('active');
        
        // Store selected size
        const hiddenInput = document.getElementById('selectedSize');
        if (hiddenInput) {
            hiddenInput.value = size;
        }
    };

    window.showSizeChart = function() {
        const modal = new bootstrap.Modal(document.getElementById('sizeChartModal'));
        modal.show();
    };

    window.addToWishlistDb = function(productId, btnElement) {
        const icon = btnElement?.querySelector('i');
        if (!icon) return;

        const isRemoving = icon.classList.contains('fas');
        const apiUrl = isRemoving ? '/product/RemoveFromWishlist' : '/product/AddToWishlist';

        // Immediate Visual Feedback
        if (isRemoving) {
            icon.classList.remove('fas', 'text-maroon');
            icon.classList.add('far');
        } else {
            icon.classList.remove('far');
            icon.classList.add('fas', 'text-maroon', 'animated', 'heartBeat');
            btnElement.style.transform = 'scale(1.2)';
            setTimeout(() => btnElement.style.transform = 'scale(1)', 200);
        }

        $.post(apiUrl, { productId: productId }, function(res) {
            if (res.success) {
                // Update Badge
                if (res.wishlistCount !== undefined) {
                    $('#wishlistBadge').text(res.wishlistCount);
                }

                Swal.fire({
                    title: isRemoving ? 'Removed from Wishlist' : 'Saved to Wishlist!',
                    text: isRemoving ? 'This piece has been removed from your selection.' : 'This piece has been saved for your future selection.',
                    icon: 'success',
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000,
                    timerProgressBar: true
                });
            } else if (res.message === "Login Required") {
                // Revert
                if (isRemoving) {
                    icon.classList.remove('far');
                    icon.classList.add('fas', 'text-maroon');
                } else {
                    icon.classList.remove('fas', 'text-maroon');
                    icon.classList.add('far');
                }
                promptLogin();
            }
        });
    };

    function promptLogin() {
        Swal.fire({
            title: 'Login Required',
            text: 'Please sign in to manage your premium collection.',
            icon: 'info',
            showCancelButton: true,
            confirmButtonText: 'Sign In',
            confirmButtonColor: '#7B2B3E'
        }).then((result) => {
            if (result.isConfirmed) { window.location.href = '/Account/Login'; }
        });
    }

    // 8. Unified Sort & Filter Logic
    window.changeSort = function(sortValue) {
        const urlParams = new URLSearchParams(window.location.search);
        urlParams.set('sort', sortValue);
        urlParams.set('page', '1');
        window.location.search = urlParams.toString();
    };

    // 9. Filter Sidebar Utilities (Taneira Style)
    window.toggleViewMore = function(listId, btn) {
        const list = document.getElementById(listId);
        const isExpanded = list.classList.toggle('expanded');
        
        if (isExpanded) {
            btn.innerHTML = "- SHOW LESS";
        } else {
            const total = list.querySelectorAll('li').length;
            btn.innerHTML = "+ " + (total - 5) + " MORE";
        }
    };

    // Initialize sidebar states
    document.querySelectorAll('.filter-list').forEach(list => {
        if (list.querySelectorAll('li').length > 5) {
            list.classList.add('has-more');
        }
    });

    document.querySelectorAll('.filter-checkbox').forEach(checkbox => {
        checkbox.addEventListener('change', function() {
            // Immediate visual feedback - although CSS handles :checked, 
            // ensuring the parent label or surrounding area reflects the state
            const label = this.closest('.filter-label');
            if (label) label.style.opacity = '0.5'; 

            const urlParams = new URLSearchParams(window.location.search);
            
            // Re-fetch all unique filter names present in the sidebar
            const activeFilterNames = new Set();
            document.querySelectorAll('.filter-checkbox').forEach(cb => {
                if (cb.name) activeFilterNames.add(cb.name);
            });
            
            // Single-select logic for specific filters like 'minDiscount'
            // If the current checkbox is one of these, we might want to clear others
            // But the current logic handles multi-select by default.
            
            activeFilterNames.forEach(name => urlParams.delete(name));

            // Rebuild params based on checked items
            document.querySelectorAll('.filter-checkbox:checked').forEach(cb => {
                if (cb.name && cb.value) {
                    urlParams.append(cb.name, cb.value);
                }
            });

            urlParams.set('page', '1');
            
            // Small delay to allow the check animation to be seen
            setTimeout(() => {
                window.location.search = urlParams.toString();
            }, 50);
        });
    });

    // 9. Quick View Redirection Polish
    document.querySelectorAll('.product-image').forEach(img => {
        img.style.cursor = "pointer";
    });

    // 10. Luxury Quick View Logic (Modern AJAX Implementation)
    let qvImages = [];
    let qvCurrentIdx = 0;
    let qvProdId = 0;

    window.quickView = function(id) {
        // Show loading toast if using Swal
        Swal.fire({
            title: 'Refining Masterpiece...',
            allowOutsideClick: false,
            didOpen: () => { Swal.showLoading(); },
            timer: 500,
            showConfirmButton: false
        });

        $.get('/product/GetQuickView/' + id, function(res) {
            if (res.success) {
                qvProdId = res.id;
                qvImages = res.images;
                qvCurrentIdx = 0;
                
                // Populate Modal Text
                $('#qv-title').text(res.name);
                $('#qv-price').text(res.price.toLocaleString('en-IN'));
                $('#qv-category').text(res.category);
                $('#qv-total-pics').text(qvImages.length);
                $('#qv-current-pic').text(1);
                
                // Set Image
                $('#qv-image').attr('src', res.primaryImage);

                // Set Rating
                $('#qvAverageRating').text(res.rating.toFixed(1));
                $('#qvRatingPrompt').text('Rate this Masterpiece');
                $('.qv-rating-widget').css('pointer-events', 'auto');
                renderQvStars(res.rating);
                
                // Set Link
                $('#qv-more-info-link').attr('href', '/product/Details/' + res.id);
                
                // Handle Stock Status
                const qvAddBtn = $('#qv-add-to-bag');
                if (res.stock <= 0) {
                    qvAddBtn.prop('disabled', true).addClass('opacity-50 pe-none text-uppercase').text('STOCKED OUT');
                } else {
                    qvAddBtn.prop('disabled', false).removeClass('opacity-50 pe-none').text('ADD TO BAG');
                }

                // Reset indicator visibility
                $('.qv-img-indicator').toggle(qvImages.length > 1);
                $('.qv-nav-arrow').toggle(qvImages.length > 1);

                // Update Wishlist State in Modal
                const qvWishlistBtn = document.querySelector('.qv-wishlist-circle');
                if (qvWishlistBtn) {
                    const qvIcon = qvWishlistBtn.querySelector('i');
                    if (qvIcon) {
                        if (res.isInWishlist) {
                            qvIcon.classList.remove('far');
                            qvIcon.classList.add('fas', 'text-maroon');
                        } else {
                            qvIcon.classList.remove('fas', 'text-maroon');
                            qvIcon.classList.add('far');
                        }
                    }
                }

                // Show Modal
                const qvModal = new bootstrap.Modal(document.getElementById('quickViewModal'));
                qvModal.show();
            } else {
                Swal.fire('Error', res.message, 'error');
            }
        });
    };

    window.nextQvImg = function() {
        if (qvImages.length <= 1) return;
        qvCurrentIdx = (qvCurrentIdx + 1) % qvImages.length;
        updateQvView();
    };

    window.prevQvImg = function() {
        if (qvImages.length <= 1) return;
        qvCurrentIdx = (qvCurrentIdx - 1 + qvImages.length) % qvImages.length;
        updateQvView();
    };

    function updateQvView() {
        const img = document.getElementById('qv-image');
        img.style.opacity = '0.5';
        setTimeout(() => {
            img.src = qvImages[qvCurrentIdx];
            img.style.opacity = '1';
            $('#qv-current-pic').text(qvCurrentIdx + 1);
        }, 150);
    }

    window.addToBagFromQv = function() {
        const qvSize = document.getElementById('qv-selectedSize')?.value;
        // For Quick View, we use the specific qv-selectedSize
        $.post('/product/AddToCart', { productId: qvProdId, size: qvSize, quantity: 1 }, function(res) {
            if (res.success) {
                Swal.fire({
                    title: 'Boutique Bag Updated!',
                    icon: 'success',
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000
                });
                $('.cart-count-badge').text(res.cartCount);
                bootstrap.Modal.getInstance(document.getElementById('quickViewModal')).hide();
            } else if (res.message === "Login Required") {
                promptLogin();
            }
        });
    };

    window.addToWishlistDbFromQv = function() {
        const btn = document.querySelector('.qv-wishlist-circle');
        window.addToWishlistDb(qvProdId, btn);
    };

    // Quick View Rating Interactive Logic
    $(document).on('mouseover', '.qv-rating-star', function() {
        const val = $(this).data('value');
        highlightQvStars(val);
    });

    $(document).on('mouseout', '.qv-rating-widget', function() {
        const currentRating = parseFloat($('#qvAverageRating').text()) || 0;
        renderQvStars(currentRating);
    });

    $(document).on('click', '.qv-rating-star', function() {
        const val = $(this).data('value');
        const prompt = $('#qvRatingPrompt');
        prompt.html("<i class='fas fa-spinner fa-spin me-2'></i> Submitting...");
        
        $.post('/product/SubmitRating', { productId: qvProdId, rating: val }, function(res) {
            if (res.success) {
                prompt.html("<span class='text-success fw-bold'><i class='fas fa-check-circle me-1'></i> Masterpiece Rated!</span>");
                $('#qvAverageRating').text(res.newRating);
                $('.qv-rating-widget').css('pointer-events', 'none');
            } else {
                prompt.text(res.message);
            }
        });
    });

    function highlightQvStars(val) {
        $('.qv-rating-star').each(function(idx) {
            if (idx < val) {
                $(this).removeClass('far').addClass('fas');
            } else {
                $(this).removeClass('fas').addClass('far');
            }
        });
    }

    function renderQvStars(rating) {
        $('.qv-rating-star').each(function(idx) {
            const starVal = idx + 1;
            if (rating >= starVal) {
                $(this).removeClass('far fa-star-half-alt').addClass('fas fa-star');
            } else if (rating >= starVal - 0.5) {
                $(this).removeClass('far fa-star').addClass('fas fa-star-half-alt');
            } else {
                $(this).removeClass('fas fa-star-half-alt').addClass('far fa-star');
            }
        });
    }

    window.shareProduct = function(productId, productName) {
        let id = productId || qvProdId;
        
        // Construct standard URL
        let shareUrl = window.location.origin + '/product/Details/' + id;
        
        // If we are already on the product details page and it's the same product, use current URL for perfect accuracy
        if (window.location.pathname.toLowerCase().includes('/product/details/' + id)) {
            shareUrl = window.location.href;
        }

        const successPopup = (url) => {
            Swal.fire({
                title: 'Heritage Link Copied!',
                html: `<div class="mt-2 mb-3 small text-muted">A direct link to this masterpiece has been saved to your collection:</div>
                       <code class="d-block p-3 bg-light rounded text-maroon mb-2" style="font-size: 0.85rem; border: 1px dashed var(--rajwadi-gold);"> ${url} </code>`,
                icon: 'success',
                toast: true,
                position: 'top-end',
                showConfirmButton: false,
                timer: 5000,
                timerProgressBar: true
            });
        };

        const copyToClipboard = (text) => {
            if (navigator.clipboard && navigator.clipboard.writeText) {
                return navigator.clipboard.writeText(text);
            } else {
                // Fallback for non-secure contexts or browsers without Clipboard API
                return new Promise((resolve, reject) => {
                    const textArea = document.createElement("textarea");
                    textArea.value = text;
                    textArea.style.position = "fixed";
                    textArea.style.left = "-9999px";
                    textArea.style.top = "0";
                    document.body.appendChild(textArea);
                    textArea.focus();
                    textArea.select();
                    try {
                        const successful = document.execCommand('copy');
                        document.body.removeChild(textArea);
                        successful ? resolve() : reject();
                    } catch (err) {
                        document.body.removeChild(textArea);
                        reject(err);
                    }
                });
            }
        };

        copyToClipboard(shareUrl)
            .then(() => successPopup(shareUrl))
            .catch(() => {
                if (navigator.share) {
                    navigator.share({ title: productName || 'Krishna Arts', url: shareUrl })
                        .catch(() => { /* Silent catch for user cancellation */ });
                } else {
                    Swal.fire({
                        title: 'Share Product',
                        html: `<p class="small text-muted mb-3">Your browser restricted automatic copying. Please copy the link below:</p>
                               <input type="text" class="form-control text-center bg-light" value="${shareUrl}" readonly onclick="this.select()">`,
                        confirmButtonText: 'Close',
                        confirmButtonColor: '#7B2B3E'
                    });
                }
            });
    };

    window.toggleProductFeedback = function(element, type) {
        const container = element.parentElement;
        const icon = element.querySelector('i');
        const isActive = icon.classList.contains('fas');

        // Reset sibling within this specific container
        container.querySelectorAll('i').forEach(i => {
            i.classList.remove('fas', 'text-maroon');
            i.classList.add('far');
        });

        if (!isActive) {
            icon.classList.remove('far');
            icon.classList.add('fas');
            if (type === 'love') icon.classList.add('text-maroon');
            
            Swal.fire({
                title: type === 'love' ? 'Love to see it!' : 'Feedback Noted',
                icon: 'success',
                toast: true,
                position: 'top-end',
                showConfirmButton: false,
                timer: 2000
            });
        }
    };

    // 11. Mobile Navigation & Mega Menu Accordion Logic
    const mobileToggle = document.getElementById('mobileMenuToggle');
    const categoryNav = document.querySelector('.category-nav-row');

    if (mobileToggle && categoryNav) {
        mobileToggle.addEventListener('click', () => {
            $(categoryNav).slideToggle(300);
            categoryNav.classList.toggle('d-none');
            categoryNav.classList.toggle('d-flex');
        });
    }

    // Mega Menu Accordion for Mobile
    if (window.innerWidth < 992) {
        document.querySelectorAll('.mega-menu-title').forEach(title => {
            title.addEventListener('click', function() {
                const list = this.nextElementSibling;
                if (list && list.classList.contains('mega-menu-list')) {
                    $(list).slideToggle(300);
                    this.parentElement.classList.toggle('active-accordion');
                }
            });
        });

        // Handle first level (Sarees, Kurtas, etc.)
        document.querySelectorAll('.cat-nav-item.has-mega-menu > a').forEach(link => {
            link.addEventListener('click', function(e) {
                if (window.innerWidth < 992) {
                    e.preventDefault();
                    const wrapper = this.nextElementSibling;
                    if (wrapper && wrapper.classList.contains('mega-menu-wrapper')) {
                        $(wrapper).slideToggle(300);
                    }
                }
            });
        });
    }

    // 12. Boutique Sidebar & Price Range Slider Logic
    const sidebar = document.getElementById('sidebarContainer');
    const productGrid = document.getElementById('productGridContainer');
    const hideSidebarBtn = document.getElementById('hideSidebar');
    const showSidebarBtn = document.getElementById('showSidebarBtn');

    if (hideSidebarBtn && showSidebarBtn && sidebar && productGrid) {
        hideSidebarBtn.addEventListener('click', () => {
            sidebar.classList.add('sidebar-removed');
            productGrid.classList.add('expanded');
            showSidebarBtn.classList.remove('d-none');
        });

        showSidebarBtn.addEventListener('click', () => {
            sidebar.classList.remove('sidebar-removed');
            productGrid.classList.remove('expanded');
            showSidebarBtn.classList.add('d-none');
        });
    }

    // Advanced URL Parameter Helper
    window.updateUrlParam = function(key, value) {
        const url = new URL(window.location.href);
        if (value) {
            url.searchParams.set(key, value);
        } else {
            url.searchParams.delete(key);
        }
        window.location.href = url.toString();
    };

    window.updateUrlParams = function(params) {
        const url = new URL(window.location.href);
        Object.keys(params).forEach(key => {
            if (params[key]) {
                url.searchParams.set(key, params[key]);
            } else {
                url.searchParams.delete(key);
            }
        });
        window.location.href = url.toString();
    };

    // Advanced Sorting Logic
    window.changeSort = function(sortVal, label) {
        if (label) {
            const labelEl = document.getElementById('currentSortLabel');
            if (labelEl) labelEl.innerText = label;
        }
        updateUrlParam('sort', sortVal);
    };

    // Dual Range Slider Logic - ROBUST MULTI-SIDEBAR SUPPORT
    const sidebars = document.querySelectorAll('.boutique-sidebar');
    
    sidebars.forEach(sidebar => {
        const minRange = sidebar.querySelector('.min-range-slider');
        const maxRange = sidebar.querySelector('.max-range-slider');
        const minInput = sidebar.querySelector('.min-price-input');
        const maxInput = sidebar.querySelector('.max-price-input');
        const sliderTrack = sidebar.querySelector('.range-slider-track');

        if (minRange && maxRange && minInput && maxInput && sliderTrack) {
            const updateSliderVisual = (e) => {
                let minVal = parseInt(minRange.value);
                let maxVal = parseInt(maxRange.value);

                // Validation - Overlap Protection
                if (maxVal - minVal < 1000) {
                    if (e && e.target && e.target.classList.contains('min-range-slider')) {
                        minRange.value = maxVal - 1000;
                    } else if (e && e.target && e.target.classList.contains('max-range-slider')) {
                        maxRange.value = parseInt(minRange.value) + 1000;
                    }
                    minVal = parseInt(minRange.value);
                    maxVal = parseInt(maxRange.value);
                }

                minInput.value = minVal;
                maxInput.value = maxVal;
                
                // Update Track VISUAL
                const minPos = ((minVal - minRange.min) / (minRange.max - minRange.min)) * 100;
                const maxPos = ((maxVal - minRange.min) / (maxRange.max - minRange.min)) * 100;
                sliderTrack.style.left = minPos + "%";
                sliderTrack.style.width = (maxPos - minPos) + "%";
            };

            // Event Listeners for Sliders
            [minRange, maxRange].forEach(input => {
                input.addEventListener('input', updateSliderVisual);
                input.addEventListener('change', () => {
                    // Sync values to other sidebars before reloading to avoid visual jump
                    document.querySelectorAll('.min-range-slider').forEach(s => s.value = minRange.value);
                    document.querySelectorAll('.max-range-slider').forEach(s => s.value = maxRange.value);
                    
                    updateUrlParams({ 'minPrice': minRange.value, 'maxPrice': maxRange.value });
                });
            });

            // Event Listeners for Manual Inputs
            [minInput, maxInput].forEach(input => {
                input.addEventListener('change', () => {
                    minRange.value = minInput.value;
                    maxRange.value = maxInput.value;
                    updateSliderVisual();
                    
                    // Sync values to other sidebars
                    document.querySelectorAll('.min-price-input').forEach(i => i.value = minInput.value);
                    document.querySelectorAll('.max-price-input').forEach(i => i.value = maxInput.value);
                    
                    updateUrlParams({ 'minPrice': minInput.value, 'maxPrice': maxInput.value });
                });
            });

            // Initial Visual Pass
            updateSliderVisual();
        }
    });

    // 10. Checkout Payment Selection & Simulation
    const checkoutForm = document.querySelector('form[action*="Checkout"]');
    if (checkoutForm) {
        const paymentRadios = document.querySelectorAll('input[name="PaymentMethod"]');
        const codSummary = document.getElementById('cod-summary');
        const onlineSummary = document.getElementById('online-summary');
        const onlineDetails = document.getElementById('online-payment-details');
        const submitBtn = checkoutForm.querySelector('button[type="submit"]');

        function updateCheckoutUI() {
            const checkedRadio = document.querySelector('input[name="PaymentMethod"]:checked');
            if(!checkedRadio) return;
            const isOnline = checkedRadio.value === "Online";
            if (isOnline) {
                codSummary.classList.add('d-none');
                onlineSummary.classList.remove('d-none');
                onlineDetails.classList.remove('d-none');
                submitBtn.innerHTML = '<i class="fas fa-lock me-2"></i> PAY SECURELY NOW';
            } else {
                codSummary.classList.remove('d-none');
                onlineSummary.classList.add('d-none');
                onlineDetails.classList.add('d-none');
                submitBtn.innerHTML = '<i class="fas fa-lock me-2"></i> PLACE ORDER';
            }
        }

        paymentRadios.forEach(r => r.addEventListener('change', updateCheckoutUI));
        updateCheckoutUI(); // Initial call

        checkoutForm.addEventListener('submit', function(e) {
            const checkedRadio = document.querySelector('input[name="PaymentMethod"]:checked');
            if(!checkedRadio) return;
            const method = checkedRadio.value;
            
            if (method === "Online" && !checkoutForm.dataset.simulated) {
                e.preventDefault();
                
                // Basic Validation for Simulation
                const activeTab = document.querySelector('#paymentTabs .nav-link.active').id;
                if (activeTab === "upi-tab") {
                    const upiId = document.getElementById('upi-id').value;
                    if (!upiId || !upiId.includes('@')) {
                        alert("Please enter a valid UPI ID (e.g. user@upi)");
                        return;
                    }
                    startPaymentSimulation("UPI: " + upiId);
                } else {
                    const cardNum = document.getElementById('card-number').value;
                    const cardExp = document.getElementById('card-expiry').value;
                    const cardCvv = document.getElementById('card-cvv').value;
                    if (!cardNum || cardNum.length < 12 || !cardExp || !cardCvv) {
                        alert("Please provide complete card details.");
                        return;
                    }
                    const last4 = cardNum.slice(-4);
                    startPaymentSimulation("Card ending in " + last4);
                }
            }
        });

        function startPaymentSimulation(detailStr) {
            const sim = document.getElementById('payment-simulator');
            const progress = document.getElementById('simulator-progress');
            const stepText = document.getElementById('simulator-step');
            
            sim.classList.remove('d-none');
            
            const steps = [
                { p: 20, t: "ENCRYPTING CONNECTION..." },
                { p: 40, t: "VERIFYING " + detailStr + "..." },
                { p: 70, t: "SECURE IDENTITY HANDSHAKE..." },
                { p: 90, t: "AUTHORIZING WITH BANK..." },
                { p: 100, t: "TRANSACTION SUCCESSFUL!" }
            ];

            let i = 0;
            const interval = setInterval(() => {
                if (i < steps.length) {
                    progress.style.width = steps[i].p + "%";
                    stepText.innerText = steps[i].t;
                    i++;
                } else {
                    clearInterval(interval);
                    setTimeout(() => {
                        checkoutForm.dataset.simulated = "true";
                        checkoutForm.submit();
                    }, 800);
                }
            }, 1000);
        }
    }

    // 11. New Address Form Submission & Simulation
    const addressForm = document.getElementById('newAddressForm');
    if (addressForm) {
        addressForm.addEventListener('submit', function(e) {
            e.preventDefault();
            
            // Validate Basic Required Fields (Browser validation handles some, but let's be safe)
            const firstName = document.getElementById('addrFirstName')?.value;
            const lastName = document.getElementById('addrLastName')?.value;
            const phone = document.getElementById('addrPhone')?.value;

            if (!firstName || !lastName || !phone) {
                Swal.fire('Incomplete Details', 'Please provide at least your full name and contact number.', 'warning');
                return;
            }

            // Show Loading State on Button
            const submitBtn = document.querySelector('button[form="newAddressForm"]');
            if (submitBtn) {
                submitBtn.disabled = true;
                submitBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span> PRESERVING DETAILS...';
            }

            // Simulate Network Delay
            setTimeout(() => {
                Swal.fire({
                    title: 'Address Preserved!',
                    text: 'Your boutique delivery location has been successfully secured.',
                    icon: 'success',
                    confirmButtonColor: '#8c2a38',
                    showClass: { popup: 'animated fadeInDown' },
                    hideClass: { popup: 'animated fadeOutUp' }
                }).then(() => {
                    // Reset Button
                    if (submitBtn) {
                        submitBtn.disabled = false;
                        submitBtn.innerHTML = 'Save Address';
                    }

                    // Reset Form
                    addressForm.reset();

                    // Close Sidebar
                    const sidebarEl = document.getElementById('addAddressSidebar');
                    if (sidebarEl) {
                        const sidebar = bootstrap.Offcanvas.getInstance(sidebarEl);
                        sidebar?.hide();
                    }
                });
            }, 1800);
        });
    }
});
