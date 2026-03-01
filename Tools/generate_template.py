import os
from PIL import Image

def generate_template(width=200, height=150, output_path="Assets/Levels/Blank_Template.png"):
    # Create a new image with a fully transparent background
    img = Image.new("RGBA", (width, height), (0, 0, 0, 0))
    pixels = img.load()

    # Draw a 5-pixel thick solid gray floor at the very bottom
    floor_color = (90, 90, 90, 255) # Hex: #5A5A5A
    for y in range(height - 5, height):
        for x in range(width):
            pixels[x, y] = floor_color
            
    # Draw 5-pixel thick walls on the very left and very right
    for y in range(height):
        # Left wall
        for x in range(5):
            pixels[x, y] = floor_color
        # Right wall
        for x in range(width - 5, width):
            pixels[x, y] = floor_color

    os.makedirs(os.path.dirname(output_path), exist_ok=True)
    img.save(output_path)
    print(f"Generated a {width}x{height} template file at {output_path}")

if __name__ == "__main__":
    generate_template()
