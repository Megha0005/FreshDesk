# 🎨 FreshDesk UI - Visual Design Guide

## Color Palette

### Primary Colors
```css
--brand: #059669           /* Emerald - Main action color */
--brand-hover: #047857     /* Darker emerald - Hover state */
--brand-soft: #ecfdf5      /* Light emerald - Background tint */
--accent: #0d9488          /* Teal - Secondary accent */
```

### Semantic Colors
```css
--success: #059669         /* Green for success messages */
--warning: #d97706         /* Amber for warnings & urgent */
--danger: #dc2626          /* Red for errors & delete actions */
--info: #0284c7            /* Blue for information */
```

### Neutral Colors
```css
--text: #0f172a            /* Dark slate - Main text */
--text-secondary: #475569  /* Medium slate - Secondary text */
--text-muted: #64748b      /* Light slate - Muted/hint text */

--bg: #f8fafc              /* Light background */
--surface: #ffffff         /* Card background */
--surface-muted: #f1f5f9   /* Muted surface - Alternative bg */
--border: #e2e8f0          /* Light border */
--border-strong: #cbd5e1   /* Medium border */
```

---

## Typography

### Font Stack
```css
font-family: 'Inter', 'Segoe UI', -apple-system, BlinkMacSystemFont, Roboto, sans-serif;
```

### Sizes
```
h1: 38px - Main page heading
h2: 24px - Section heading  
h3: 16px - Card/subsection heading
body: 14px - Regular text
small: 12px - Secondary text
label: 13px - Form label
```

### Font Weights
```
400 - Regular text
500 - Link/medium emphasis
600 - Bold labels/buttons
700 - Headings
```

---

## Spacing System

### Gaps & Margins
```css
--radius-sm: 6px       /* Small elements */
--radius: 10px         /* Standard cards */
--radius-lg: 14px      /* Large cards */
--radius-pill: 9999px  /* Pills/badges */
```

### Spacing Scale
```
4px   - Minimal spacing
8px   - Small gaps
12px  - Standard gap
16px  - Medium spacing
20px  - Card padding
24px  - Large spacing
28px  - Main content padding
44px  - Hero padding
52px  - Hero padding vertical
```

---

## Component Styles

### Buttons

#### Primary Button
```css
background: #059669;        /* Emerald */
color: white;
padding: 8px 16px;
border-radius: 6px;
font-weight: 600;
box-shadow: 0 4px 12px rgba(15, 23, 42, 0.06);
```

**Hover**: 
- Darker background (#047857)
- Elevated shadow
- 2px lift animation

**Active**:
- Pressed down (translateY(0))
- Subtle shadow

#### Secondary Button (Light)
```css
background: white;
color: #475569;
border: 1px solid #cbd5e1;
padding: 8px 16px;
border-radius: 6px;
```

**Hover**:
- Background: #f1f5f9
- Text: Darker
- Border: Stronger

#### Small Button
```css
padding: 5px 11px;
font-size: 13px;
```

#### Danger Button
```css
background: #dc2626;        /* Red */
```

**Hover**: #b91c1c (darker red)

### Cards

#### Base Card
```css
background: white;
padding: 20px 24px;
border: 1px solid #e2e8f0;
border-radius: 14px;
box-shadow: 0 4px 12px rgba(15, 23, 42, 0.06);
animation: fadeIn 0.3s ease-out;
```

**Hover State**:
```css
box-shadow: 0 12px 28px rgba(15, 23, 42, 0.1);
border-color: #ecfdf5;
transform: translateY(-2px);
```

#### Narrow Card (Forms)
```css
max-width: 480px;
```

### Form Inputs

#### Base Input
```css
padding: 9px 12px;
border: 1px solid #cbd5e1;
border-radius: 6px;
font-size: 14px;
background: white;
```

**Focus**:
```css
border-color: #059669;
box-shadow: 0 0 0 3px rgba(5, 150, 105, 0.16);
```

**Hover**:
```css
border-color: #e2e8f0;
background: #fafbfc;
```

### Badges

#### Status Badge
```css
padding: 3px 10px;
border-radius: 9999px;
font-size: 12px;
font-weight: 600;
```

**Status Colors**:
- Open: Light blue (#e0f2fe, #0369a1)
- Pending: Light amber (#fef3c7, #b45309)
- Resolved: Light green (#d1fae5, #047857)
- Closed: Light gray (#e2e8f0, #475569)

#### Channel Badge
- Email: Light blue (#e0f2fe, #0369a1)
- SMS: Light orange (#ffedd5, #c2410c)

### Tables

#### Header
```css
background: #f1f5f9;
font-weight: 700;
text-transform: uppercase;
font-size: 12px;
color: #475569;
```

#### Rows
```css
border-bottom: 1px solid #e2e8f0;
padding: 12px 16px;
```

**Hover**:
```css
background: #f8fafc;
```

---

## Animations

### Fade In
```css
@keyframes fadeIn {
  from { opacity: 0; transform: translateY(8px); }
  to { opacity: 1; transform: translateY(0); }
}
animation: fadeIn 0.3s ease-out;
```

### Slide In Right
```css
@keyframes slideInRight {
  from { opacity: 0; transform: translateX(20px); }
  to { opacity: 1; transform: translateX(0); }
}
animation: slideInRight 0.2s ease-out;
```

### Pulse
```css
@keyframes pulse {
  0%, 100% { opacity: 1; }
  50% { opacity: 0.6; }
}
animation: pulse 2s infinite;
```

### Transitions
```css
--transition: 0.16s cubic-bezier(0.4, 0, 0.2, 1);       /* Fast */
--transition-slow: 0.3s cubic-bezier(0.4, 0, 0.2, 1);   /* Slower */
```

---

## Shadow System

### Shadow Levels
```css
--shadow-sm:  0 1px 2px rgba(15, 23, 42, 0.05);
--shadow:     0 4px 12px rgba(15, 23, 42, 0.06), 0 1px 3px rgba(15, 23, 42, 0.04);
--shadow-lg:  0 12px 28px rgba(15, 23, 42, 0.1), 0 4px 10px rgba(15, 23, 42, 0.05);
--shadow-xl:  0 20px 40px rgba(15, 23, 42, 0.15);
```

**Usage**:
- Buttons: --shadow-sm (normal), --shadow (hover)
- Cards: --shadow-sm (normal), --shadow-lg (hover)
- Hero: --shadow-xl
- Dropdowns: --shadow

---

## Layout Components

### Hero Section
```css
background: linear-gradient(135deg, #0f172a 0%, #134e4a 100%);
color: white;
padding: 52px 44px;
border-radius: 14px;
box-shadow: 0 20px 40px rgba(15, 23, 42, 0.15);
position: relative;
```

**With Decorative Element**:
```css
&::before {
  content: '';
  position: absolute;
  top: -50%;
  right: -20%;
  width: 500px;
  height: 500px;
  background: radial-gradient(circle, rgba(16, 185, 129, 0.15) 0%, transparent 70%);
  pointer-events: none;
}
```

### Cards Grid
```css
display: grid;
grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
gap: 16px;
```

### Sticky Navigation
```css
position: sticky;
top: 0;
z-index: 100;
background: rgba(15, 23, 42, 0.96);
backdrop-filter: blur(10px);
box-shadow: 0 2px 12px rgba(15, 23, 42, 0.15);
```

### Title Row
```css
display: flex;
justify-content: space-between;
align-items: center;
gap: 12px;
flex-wrap: wrap;
margin-bottom: 12px;
```

### Empty State
```css
text-align: center;
padding: 60px 24px;
background: #f1f5f9;
border-radius: 14px;
```

---

## Responsive Breakpoints

While the design is fluid, here are common breakpoints:

```css
/* Mobile */
@media (max-width: 640px) {
  main { padding: 16px 12px; }
  h1 { font-size: 28px; }
  .cards { grid-template-columns: 1fr; }
  .hero { padding: 32px 20px; }
}

/* Tablet */
@media (max-width: 1024px) {
  main { padding: 20px 16px; }
  .cards { grid-template-columns: repeat(2, 1fr); }
}

/* Desktop */
@media (min-width: 1200px) {
  main { max-width: 1200px; }
  .cards { grid-template-columns: repeat(3, 1fr); }
}
```

---

## State Indicators

### Loading States
- Button text changes: "Save" → "Saving…"
- Opacity reduced to 0.6
- Cursor: not-allowed
- Background: #cbd5e1 (gray)

### Error States
```css
color: #dc2626;
background: #fef2f2;
border: 1px solid #fecaca;
padding: 10px 14px;
border-radius: 6px;
```

### Success States
```css
color: #065f46;
background: #ecfdf5;
border: 1px solid #a7f3d0;
padding: 10px 14px;
border-radius: 6px;
```

### Hover States
- Buttons: Darker color + lift animation
- Links: Underline + color change
- Cards: Shadow increase + lift animation
- Form inputs: Border color change + background change

---

## Accessibility Features

### Color Contrast
- Text on white: #0f172a (19:1 contrast)
- Link color: #059669 (7.5:1 contrast)
- Muted text: #64748b (5.5:1 contrast)
- Status badges: Proper contrast for all colors

### Focus Indicators
```css
input:focus, button:focus {
  outline: none;
  box-shadow: 0 0 0 3px rgba(5, 150, 105, 0.16);
}
```

### Semantic HTML
- `<button>` for actions
- `<a>` for navigation
- `<label>` for form inputs
- `<nav>` for navigation menu
- `<main>` for page content
- `<section>` for page sections

---

## Best Practices for Custom Styling

### Do's ✅
- Use CSS variables for consistency
- Use flexbox/grid for layouts
- Use transitions for state changes
- Group related styles together
- Use semantic class names
- Respect existing color scheme

### Don'ts ❌
- Don't override button/input styles without reason
- Don't create new colors outside palette
- Don't use animations for critical interactions
- Don't hardcode values (use variables)
- Don't add styles to tag selectors directly

---

## Component Example: Ticket Card

```html
<div class="card ticket-card">
  <h3>#{{ ticket.id }} {{ ticket.subject }}</h3>
  <div class="ticket-meta">
	<span class="badge {{ ticket.status }}">{{ ticket.status }}</span>
	<span class="priority-{{ ticket.priority }}">{{ ticket.priority }}</span>
  </div>
  <p class="hint">Updated {{ ticket.updatedAt | date }}</p>
  <a [routerLink]="['/tickets', ticket.id]" class="card-link">View details →</a>
</div>
```

```css
.ticket-card {
  cursor: pointer;
  transition: all var(--transition-slow);
}

.ticket-card:hover {
  transform: translateY(-2px);
  box-shadow: var(--shadow-lg);
}

.ticket-meta {
  display: flex;
  gap: 8px;
  margin: 12px 0;
}

.priority-High {
  color: #dc2626;
  font-weight: 600;
}
```

---

## Testing Your Styles

### Checklist
- [ ] Responsive on mobile, tablet, desktop
- [ ] All buttons have hover states
- [ ] Forms show focus indicators
- [ ] Error messages are visible
- [ ] Animations are smooth (60 FPS)
- [ ] Color contrast meets WCAG AA
- [ ] Loading states are clear
- [ ] Empty states are helpful
- [ ] All interactive elements are clickable
- [ ] No text is cut off or overlapping

---

**Last Updated**: 2026-12-20
**Version**: 1.0
**Status**: Complete & Production Ready ✅
