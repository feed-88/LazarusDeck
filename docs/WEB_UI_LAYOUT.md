# Shared Web UI Layout

This guide defines the reusable visual structure for LazarusDeck web pages. The Windows HTTP server injects `web/sidebar.html` at `<!-- SIDEBAR -->` and `web/shared.css` at `<!-- TP_SHARED_STYLES -->`. Keep both placeholders exactly once in every embedded page that uses the shared interface.

## Page structure

Use the following hierarchy:

- `.tp-page-shell`: main content area, sized around the shared navigation rail and responsive breakpoints.
- `.tp-page-header`: compact top bar for connection state, page context, clock, or other persistent status.
- `.tp-page-actions`: reserved area in the header for actions owned by the current page. Do not move page-specific controls into shared JavaScript.
- `.tp-page-intro`: page introduction panel, containing `.tp-page-eyebrow`, `.tp-page-title`, and `.tp-page-description`.
- `.tp-page-card`: shared surface treatment for groups of content. Page-specific classes may add dimensions or internal layout.

Example:

```html
<main class="tp-page-shell">
  <header class="tp-page-header">
    <span>Page context</span>
    <div class="tp-page-actions">
      <!-- Controls owned by this page -->
    </div>
  </header>
  <section class="tp-page-intro">
    <div class="tp-page-eyebrow">SECTION</div>
    <h1 class="tp-page-title">Page title</h1>
    <p class="tp-page-description">Short explanation.</p>
  </section>
  <section class="tp-page-card">
    <!-- Page-specific content -->
  </section>
</main>
```

Dashboard and Settings use this structure as well; Games remains the original pilot page.

## Ownership and compatibility

- Shared CSS owns the common page frame, typography, backgrounds, surfaces, and responsive spacing.
- Each page owns its controls, data, API calls, event handlers, and domain-specific layout. The header actions area must remain available for those controls.
- Reuse existing preference keys and theme behavior; do not introduce a second theme or sidebar state.
- Keep CSS and JavaScript compatible with the documented Android 4.4 / Chromium 30 minimum. Avoid CSS Grid, custom properties, `gap`, `object-fit`, and `inset`; use prefixed flexbox declarations and explicit margins where needed.
- Add a focused resource-level test when a page is migrated, and verify desktop, tablet, touch, dark theme, and light theme. Clearly report any manual WebView checks that were not performed.
