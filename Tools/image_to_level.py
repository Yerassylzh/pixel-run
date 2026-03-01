import sys
import json
from PIL import Image
import os

def hex_to_rgba(hex_code):
    """Convert hex string (e.g., #FFFFFF or #FFFFFFFF) to RGBA tuple."""
    hex_code = hex_code.lstrip('#')
    if len(hex_code) == 6:
        return tuple(int(hex_code[i:i+2], 16) for i in (0, 2, 4)) + (255,)
    elif len(hex_code) == 8:
        return tuple(int(hex_code[i:i+2], 16) for i in (0, 2, 4, 6))
    return None

def rgba_to_hex(r, g, b, a):
    """Convert RGBA to an 8-character hex string representing color."""
    if a == 255:
        return f"#{r:02x}{g:02x}{b:02x}".upper()
    return f"#{r:02x}{g:02x}{b:02x}{a:02x}".upper()

def process_image(image_path, empty_hex_colors, upper_fill, bottom_fill, level_id):
    # Convert empty colors to a set of RGBA tuples for easy matching
    empty_rgba_set = set()
    for h in empty_hex_colors:
        rgba = hex_to_rgba(h)
        if rgba:
            empty_rgba_set.add(rgba)
            # Also add the RGB-only version (alpha=255) if it's a 6-char hex
            if len(h.lstrip('#')) == 6:
                empty_rgba_set.add(rgba[:3])

    try:
        img = Image.open(image_path)
        img = img.convert("RGBA")
    except Exception as e:
        print(f"Error loading image '{image_path}': {e}")
        return

    width, height = img.size
    
    print(f"Image size: {width}x{height}")

    layout = []
    
    # Read pixels top-to-bottom, left-to-right
    for y in range(height):
        row_cells = []
        for x in range(width):
            pixel = img.getpixel((x, y))
            
            # Check if this pixel is perfectly transparent OR defined as an "empty" color
            if pixel[3] == 0 or pixel in empty_rgba_set or pixel[:3] in empty_rgba_set:
                row_cells.append("")
            else:
                row_cells.append(rgba_to_hex(*pixel))
                
        layout.append({"cells": row_cells})

    level_data = {
        "levelId": level_id,
        "upperFillColor": upper_fill,
        "bottomFillColor": bottom_fill,
        "layout": layout
    }

    # Output JSON file
    output_filename = f"{level_id}.json"
    output_path = os.path.join(os.path.dirname(image_path), output_filename)
    
    with open(output_path, "w") as f:
        json.dump(level_data, f, indent=2)
        
    print(f"Successfully generated: {output_path}")

if __name__ == "__main__":
    import argparse
    
    parser = argparse.ArgumentParser(description="Convert an image (e.g. from Piskel) to a Pixel Path level JSON.")
    parser.add_argument("image", help="Path to the input image (e.g. level.png)")
    parser.add_argument("--id", default="Level_001", help="Level ID output string")
    parser.add_argument("--upper", default="#111111", help="Hex color for the upper screen padding")
    parser.add_argument("--bottom", default="#222222", help="Hex color for the bottom screen padding")
    parser.add_argument("--empty", nargs="*", default=["#FFFFFF", "#000000"], 
                        help="List of hex colors to treat as empty/transparent space in the image (e.g. --empty #FFFFFF #FF00FF )")
    
    args = parser.parse_args()
    
    process_image(args.image, args.empty, args.upper, args.bottom, args.id)
