import { Injectable, computed, effect, signal } from '@angular/core';

export type ThemeMode = 'light' | 'dark' | 'system';
export type ResolvedTheme = 'light' | 'dark';

const STORAGE_KEY = 'tiffin-admin-theme';

/**
 * Manages light, dark, and system theme preferences for the admin portal.
 */
@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly mediaQuery =
    typeof window !== 'undefined' && typeof window.matchMedia === 'function'
      ? window.matchMedia('(prefers-color-scheme: dark)')
      : null;

  private readonly systemPrefersDark = signal<boolean>(this.mediaQuery?.matches ?? false);

  readonly mode = signal<ThemeMode>(this.readStoredMode());

  readonly resolvedTheme = computed<ResolvedTheme>(() => {
    const current = this.mode();
    if (current !== 'system') {
      return current;
    }
    return this.systemPrefersDark() ? 'dark' : 'light';
  });

  readonly icon = computed<string>(() => {
    switch (this.mode()) {
      case 'light':
        return 'light_mode';
      case 'dark':
        return 'dark_mode';
      case 'system':
        return 'brightness_auto';
    }
  });

  readonly tooltip = computed<string>(() => {
    switch (this.mode()) {
      case 'light':
        return 'Theme: Light (click to switch to Dark)';
      case 'dark':
        return 'Theme: Dark (click to switch to System)';
      case 'system':
        return 'Theme: System (click to switch to Light)';
    }
  });

  constructor() {
    this.mediaQuery?.addEventListener('change', (event) => {
      this.systemPrefersDark.set(event.matches);
    });

    effect(() => {
      const resolved = this.resolvedTheme();
      const root = document.documentElement;
      root.setAttribute('data-theme', resolved);
      root.style.colorScheme = resolved;
    });
  }

  setMode(mode: ThemeMode): void {
    this.mode.set(mode);
    try {
      localStorage.setItem(STORAGE_KEY, mode);
    } catch {
      // Ignore storage errors in restricted browser contexts.
    }
  }

  cycleMode(): void {
    const next: Record<ThemeMode, ThemeMode> = {
      system: 'light',
      light: 'dark',
      dark: 'system'
    };
    this.setMode(next[this.mode()]);
  }

  private readStoredMode(): ThemeMode {
    try {
      const stored = localStorage.getItem(STORAGE_KEY);
      if (stored === 'light' || stored === 'dark' || stored === 'system') {
        return stored;
      }
    } catch {
      // Ignore storage errors in restricted browser contexts.
    }
    return 'system';
  }
}
