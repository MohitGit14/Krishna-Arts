// sw.js - Minimal Service Worker for PWA functionality
self.addEventListener('install', (event) => {
    // Force the waiting service worker to become the active service worker.
    self.skipWaiting();
});

self.addEventListener('activate', (event) => {
    // Become available to all pages immediately
    event.waitUntil(clients.claim());
});

self.addEventListener('fetch', (event) => {
    // Serve from network (can be expanded for offline support later)
    event.respondWith(fetch(event.request));
});
