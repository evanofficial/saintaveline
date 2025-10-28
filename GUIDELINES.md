## Development Guidelines

## Coding Guidelines

### Code Style
- Use consistent indentation (4 spaces).
- Follow naming conventions
    - Classes: PascalCase
    - Methods: PascalCase
    - Member Variables: _underscoreCamelCase
    - Constants: ALL_CAPS_WITH_UNDERSCORES
- Include comments and documentation for complex logic.

### Version Control
- Commit frequently with clear messages.
- Use feature branches for new features or bug fixes.


## Asset Guidelines

### New Assets
- Ensure all assets are optimized for performance.

### Color Palette

The palette is deliberately **minimal and high-contrast** to reinforce the oppressive, low-light horror atmosphere while keeping UI legible.

| Role                        | Hex       | Preview                              |
|-----------------------------|-----------|--------------------------------------|
| **Primary Background**      | `#000000` | <span style="display:inline-block;width:100px;height:20px;background:#0f0f0f;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span> |
| **Primary Foreground / Text**| `#F0F0F0` | <span style="display:inline-block;width:100px;height:20px;background:#F0F0F0;color:#000;padding:2px 6px;font-family:monospace;letter-spacing:2px;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span> |
| **Accent / Hazard**         | `#506C64` | <span style="display:inline-block;width:100px;height:20px;background:#506C64;color:#fff;padding:2px 6px;font-family:monospace;letter-spacing:2px;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span> |
| **Secondary Accent / UI Highlight** | `#A1C4B9` | <span style="display:inline-block;width:100px;height:20px;background:#A1C4B9;color:#000;padding:2px 6px;font-family:monospace;letter-spacing:2px;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span> |
| **Critical / Damage**       | `#8A2B2B` | <span style="display:inline-block;width:100px;height:20px;background:#8A2B2B;color:#fff;padding:2px 6px;font-family:monospace;letter-spacing:2px;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span> |

> **Preview legend**: Each block is a 20-character-wide inline code span with the color as background and white text for visibility.

#### Usage rules
1. **Never** use colors outside this table unless explicitly approved in a design review.
2. Keep **contrast ratios** ≥ 7:1 for text on background (`#F0F0F0` on `#000000` satisfies AA large-text).
3. For **temporary visual effects** (muzzle flash, explosion glow) you may briefly exceed the palette, but return to it within **≤ 0.3 s**.
4. Export palette as **CSS variables** (see `src/styles/_palette.scss`) and **Unity Color assets** (`Assets/Palette/`) for runtime consistency.

#### Adding a new color
- Propose a **semantic role** (e.g., “Success”, “Disabled”).
- Provide **hex**, **contrast check**, and a **mockup**.
- Update this table **and** the SCSS/Unity files in the same PR.
