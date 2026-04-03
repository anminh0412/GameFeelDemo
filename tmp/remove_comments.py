import re
import os
import sys

def remove_comments(text):
    # Regex for C# comments
    # 1. Matches strings to protect them (not captured/ignored later)
    # 2. Matches single line comments //
    # 3. Matches multi line comments /* */
    pattern = r'(\"(?:\\\\|\\\"|[^\"])*\")|(\/\/[^\n]*)|(\/\*[\s\S]*?\*\/)'
    
    def replacer(match):
        # If it's a string, return it as is
        if match.group(1):
            return match.group(1)
        # Otherwise, it's a comment, return empty string (or whitespace if needed)
        else:
            return ""

    return re.sub(pattern, replacer, text)

def process_file(filepath):
    try:
        with open(filepath, 'r', encoding='utf-8') as f:
            content = f.read()
        
        new_content = remove_comments(content)
        
        # Clean up empty lines that only contained comments (optional but cleaner)
        # However, user only asked for comment removal.
        
        with open(filepath, 'w', encoding='utf-8') as f:
            f.write(new_content)
        print(f"Processed: {filepath}")
    except Exception as e:
        print(f"Error processing {filepath}: {e}")

if __name__ == "__main__":
    directory = r"d:\UnityProject\gameFeelDemo\Assets\Script"
    for root, dirs, files in os.walk(directory):
        for file in files:
            if file.endswith(".cs"):
                process_file(os.path.join(root, file))
