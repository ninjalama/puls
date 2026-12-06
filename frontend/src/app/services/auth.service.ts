import { HttpClient } from '@angular/common/http';
import { computed, inject, Service, signal } from '@angular/core';

export interface Claim {
    type: string;
    value: string;
}

@Service()
export class AuthService {
    private readonly http = inject(HttpClient);

    readonly claims = signal<Claim[] | null>(null);

    readonly isLoggedIn = computed(() => this.claims() !== null);
    readonly userName = computed(() => this.claim('name'));

    // Bff-en sender med egen utloggings-URL (med sesjons-id) som claimet "bff:logout_url"
    private readonly logoutUrl = computed(() => this.claim('bff:logout_url'));

    loadUser(): void {
        this.http.get<Claim[]>('/bff/user').subscribe({
            next: claims => this.claims.set(claims),
            error: () => this.claims.set(null),
        });
    }

    login(): void {
        window.location.href = '/bff/login';
    }

    logout(): void {
        const url = this.logoutUrl();
        if (url) {
            window.location.href = url;
        }
    }

    private claim(type: string): string | null {
        return this.claims()?.find(c => c.type === type)?.value ?? null;
    }
}
