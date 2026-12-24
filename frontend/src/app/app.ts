import { afterNextRender, Component } from '@angular/core';
import { Auth } from './features/auth/auth';

@Component({
  selector: 'app-root',
  imports: [Auth],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  constructor() {
    // Every error message disappears after 15 seconds.
    // A new error message restarts its own 15-second timer.
    afterNextRender(() => {
      const timers = new WeakMap<Element, ReturnType<typeof setTimeout>>();
      const schedule = (el: Element) => {
        const old = timers.get(el);
        if (old) clearTimeout(old);
        (el as HTMLElement).style.display = '';
        timers.set(el, setTimeout(() => {
          (el as HTMLElement).style.display = 'none';
        }, 15000));
      };
      const scan = (root: ParentNode) => {
        root.querySelectorAll?.('.error, [role="alert"]').forEach(schedule);
      };
      scan(document.body);
      new MutationObserver((mutations) => {
        for (const mutation of mutations) {
          mutation.addedNodes.forEach((node) => {
            if (node instanceof Element) {
              if (node.matches('.error, [role="alert"]')) schedule(node);
              scan(node);
            }
          });
          if (mutation.type === 'characterData') {
            const el = mutation.target.parentElement?.closest('.error, [role="alert"]');
            if (el) schedule(el);
          }
        }
      }).observe(document.body, { childList: true, subtree: true, characterData: true });
    });
  }
}
