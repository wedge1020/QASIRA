#!/usr/bin/env python3
"""croc_fill.py -- the green that is missing from the Crocodile's head and limbs, as a picture of its own.

The author's Crocodile (gfx/actors2.png, 4 cells of 80 x 80 from (0, 272)) has clear pixels inside its outline, where the
green of its snout, arms and legs should be: in the marsh the water shows through them, and that looks right; on the dark stage of the
cast its face is gone. His picture stays as it is. This fills the holes, and nothing else, in four cells of their own from
(320, 272), which were empty; Foe.SpriteAtFrame draws them under him (Gfx.CrocFill). If the holes are ever painted in
the picture itself, these are simply hidden behind it.
Like the others here it writes to obj/art/ (handmade.py).
    python3 art/croc_fill.py
"""
import handmade
from collections import Counter
from PIL import Image

X, Y, TO, CELL = 0, 272, 320, 80
GREEN, SHADE = (83, 137, 103, 255), (60, 100, 84, 255)


def holes(cell):
    """The clear art pixels (2 x 2 screen pixels) that the outside cannot reach."""
    n = CELL // 2
    clear = {(x, y) for x in range(n) for y in range(n) if cell.getpixel((x * 2, y * 2))[3] < 128}
    todo = [p for p in clear if p[0] in (0, n - 1) or p[1] in (0, n - 1)]
    seen = set(todo)
    while todo:
        x, y = todo.pop()
        for p in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if p in clear and p not in seen:
                seen.add(p)
                todo.append(p)
    return clear - seen


def main():
    im = Image.open(handmade.base("actors2.png")).convert("RGBA")
    cells = [im.crop((X + c * CELL, Y, X + (c + 1) * CELL, Y + CELL)) for c in range(4)]
    # the last cell is the first one in the greys of a blow: which grey stands for which green
    grey = {}
    for ink in (GREEN, SHADE):
        met = Counter(cells[3].getpixel((x, y)) for x in range(CELL) for y in range(CELL) if cells[0].getpixel((x, y)) == ink)
        grey[ink] = met.most_common(1)[0][0]
    for c, cell in enumerate(cells):
        gone = holes(cell)
        for x, y in gone:
            ink = GREEN if (x, y + 1) in gone else SHADE        # darker along the lower edge
            if (x, y - 1) not in gone and (x, y + 1) not in gone:
                ink = GREEN
            box = (TO + c * CELL + x * 2, Y + y * 2)
            assert all(im.getpixel((box[0] + i, box[1] + j))[3] == 0 for i in (0, 1) for j in (0, 1)), "that place is taken"
            im.paste(ink if c < 3 else grey[ink], box + (box[0] + 2, box[1] + 2))
        print("cell %d: %d art pixels" % (c, len(gone)))
    im.save(handmade.out("actors2.png"), optimize=True)


if __name__ == "__main__":
    main()
