/* tonewav -- preview a V32SYNTH .tone file without a cartridge:
 *   tonewav FILE.tone                      check every song (length, peak, clipping)
 *   tonewav FILE.tone SONG OUT.wav [LOOPS] render one
 * build: cc -O2 -I$V32CC/src -o tonewav tonewav.c $V32CC/src/v32synth.c -lm */
#include <stdio.h>
#include <stdlib.h>
#include <math.h>
#include "v32synth.h"
int main(int ac, char **av)
{
    char err[512]; V32SDoc *d; int i; long ls;
    if (ac < 2) { fprintf(stderr, "tonewav FILE.tone [SONG OUT.wav [LOOPS]]\n"); return 2; }
    d = v32s_load(av[1], err, sizeof err);
    if (!d) { fprintf(stderr, "%s\n", err); return 1; }
    for (i = 0; i < d->nsongs; i++) {
        float *st = 0, pk = 0; long n, k;
        if (ac >= 4 && i != v32s_find_song(d, av[2])) continue;
        n = v32s_render(d, i, ac > 4 ? atoi(av[4]) : 1, &st, &ls);
        for (k = 0; k < 2 * n; k++) if (fabsf(st[k]) > pk) pk = fabsf(st[k]);
        printf("%-12s %-4s %d ch %7.2f s  peak %.2f%s", d->songs[i].name, d->songs[i].is_sfx ? "sfx" : "song",
               d->songs[i].nch, n / 44100.0, pk, v32s_render_wraps ? "  WRAPS (too loud)" : "");
        for (k = 0; k < d->songs[i].nch; k++) printf(" %ld", d->songs[i].ch[k].frames);
        printf("\n");
        if (ac >= 4) v32s_write_wav(av[3], st, n);
        free(st);
    }
    return 0;
}
