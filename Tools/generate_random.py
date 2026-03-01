import json
import random
import os

def generate_random_level_json(width=500, height=100, filename="Random_Level.json"):
    colors = {
        "red": "#FF0000",
        "green": "#00FF00",
        "blue": "#0000FF",
        "orange": "#FFA500",
        "empty": ""
    }
    
    paintable_colors = [colors["red"], colors["blue"], colors["orange"]]
    floor_height = height - 20
    
    # We will build a 2D grid first
    grid = [[colors["empty"] for _ in range(width)] for _ in range(height)]
    
    # Generate the floor across the bottom
    for x in range(width):
        for y in range(floor_height, height):
            grid[y][x] = colors["green"]
            
    # Sprinkle random clusters in the sky
    num_clusters = width // 10 
    for _ in range(num_clusters):
        cluster_color = random.choice(paintable_colors)
        
        start_x = random.randint(10, width - 20)
        start_y = random.randint(20, floor_height - 10)
        
        cluster_width = random.randint(2, 12)
        cluster_height = random.randint(2, 6)
        
        for dx in range(cluster_width):
            for dy in range(cluster_height):
                px = start_x + dx
                py = start_y + dy
                if px < width and py < height:
                    grid[py][px] = cluster_color
                    
    # Format according to our C# LevelLoader protocol
    level_data = {
        "levelId": filename.replace(".json", ""),
        "upperFillColor": "#87CEEB", # Sky Blue
        "bottomFillColor": "#8B4513", # Dirt Brown
        "layout": []
    }
    
    for y in range(height):
        row_dict = {
            "cells": grid[y]
        }
        level_data["layout"].append(row_dict)
        
    save_path = os.path.join("Assets", "Levels", filename)
    os.makedirs(os.path.dirname(save_path), exist_ok=True)
    
    with open(save_path, 'w') as f:
        json.dump(level_data, f, indent=2)
        
    print(f"Random level JSON perfectly generated at {save_path}!")

if __name__ == "__main__":
    generate_random_level_json(width=500, height=100)
