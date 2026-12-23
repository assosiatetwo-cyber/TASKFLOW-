import { inject, Injectable, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { CreateOrganizationRequest, Organization } from '../../shared/models/api.models';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class OrganizationStore {
  private readonly api = inject(ApiService);

  readonly organizations = signal<Organization[]>([]);
  readonly selectedOrganization = signal<Organization | null>(null);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.api.getOrganizations()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (organizations) => {
          this.organizations.set(organizations);
          this.selectedOrganization.set(
            organizations.find((item) => item.id === this.selectedOrganization()?.id)
              ?? organizations[0]
              ?? null,
          );
        },
        error: () => this.error.set('Could not load organizations.'),
      });
  }

  create(request: CreateOrganizationRequest): void {
    this.loading.set(true);
    this.error.set(null);

    this.api.createOrganization(request)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (organization) => {
          this.organizations.update((items) => [...items, organization]);
          this.selectedOrganization.set(organization);
        },
        error: () => this.error.set('Could not create organization.'),
      });
  }

  select(organization: Organization): void {
    this.selectedOrganization.set(organization);
  }
}
