"""handmade.py -- keeps the drawing scripts of this folder away from the author's pictures.

The pictures in gfx/ are the author's own art. The scripts here drew the first ones, and nothing in the build runs
them any more. Whoever runs one by hand still gets its pictures, but in obj/art/, with the index file it writes: gfx/ and
src/ stay as they are. To use a picture from there, copy it over by hand."""
import os

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DRAWN = os.path.join(ROOT, "obj", "art")


def out(name):
    """Where a script may write what it calls `name`: "actors.png", "SpriteIndex.cs"..."""
    os.makedirs(DRAWN, exist_ok=True)
    path = os.path.join(DRAWN, name)
    print("%s goes into obj/art/ (gfx/ and src/ hold the author's work: nothing there is touched)" % name)
    return path


def base(name):
    """The author's picture, for a script that adds to a copy of it."""
    return os.path.join(ROOT, "gfx", name)
