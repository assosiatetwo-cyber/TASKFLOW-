import { Component } from '@angular/core';

@Component({
  selector: 'app-dashboard',
  template: `
    <section class="mx-auto max-w-[1440px] px-4 py-5 sm:px-6 lg:px-8">
      <header class="mb-6 flex items-center justify-between">
        <div>
          <p class="text-sm text-[var(--tf-muted)]">BrightSoft / Overview</p>
          <h1 class="mt-1 text-2xl font-semibold">Good morning, Bright</h1>
        </div>
        <button class="h-10 rounded-md bg-[var(--tf-primary)] px-4 text-sm font-semibold text-white">New task</button>
      </header>

      <div class="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        @for (metric of metrics; track metric.label) {
          <article class="rounded-lg border border-[var(--tf-line)] bg-[var(--tf-panel)] p-5">
            <p class="text-sm text-[var(--tf-muted)]">{{ metric.label }}</p>
            <div class="mt-3 flex items-end justify-between">
              <strong class="text-3xl">{{ metric.value }}</strong>
              <span class="text-xs font-medium text-[var(--tf-success)]">{{ metric.change }}</span>
            </div>
          </article>
        }
      </div>

      <div class="mt-5 grid gap-5 xl:grid-cols-[minmax(0,1fr)_320px]">
        <article class="rounded-lg border border-[var(--tf-line)] bg-[var(--tf-panel)]">
          <header class="flex h-14 items-center justify-between border-b border-[var(--tf-line)] px-5">
            <h2 class="font-semibold">Active projects</h2>
            <button class="text-sm text-[var(--tf-primary)]">View all</button>
          </header>
          <div class="divide-y divide-[var(--tf-line)]">
            @for (project of projects; track project.name) {
              <div class="flex items-center gap-4 px-5 py-4">
                <span class="grid size-9 place-items-center rounded-md bg-blue-50 text-sm font-bold text-blue-700">{{ project.initial }}</span>
                <div class="min-w-0 flex-1">
                  <p class="truncate text-sm font-semibold">{{ project.name }}</p>
                  <p class="mt-1 text-xs text-[var(--tf-muted)]">{{ project.members }} members · {{ project.tasks }} tasks</p>
                </div>
                <div class="w-24">
                  <div class="h-1.5 overflow-hidden rounded-full bg-slate-100"><div class="h-full bg-blue-500" [style.width.%]="project.progress"></div></div>
                  <p class="mt-1 text-right text-xs text-[var(--tf-muted)]">{{ project.progress }}%</p>
                </div>
              </div>
            }
          </div>
        </article>

        <aside class="rounded-lg border border-[var(--tf-line)] bg-[var(--tf-panel)] p-5">
          <h2 class="font-semibold">Workload</h2>
          <div class="mt-5 space-y-4">
            @for (person of workload; track person.name) {
              <div>
                <div class="mb-2 flex justify-between text-sm"><span>{{ person.name }}</span><span class="text-[var(--tf-muted)]">{{ person.tasks }} tasks</span></div>
                <div class="h-2 overflow-hidden rounded-full bg-slate-100"><div class="h-full rounded-full bg-emerald-500" [style.width.%]="person.load"></div></div>
              </div>
            }
          </div>
        </aside>
      </div>
    </section>
  `,
})
export class Dashboard {
  protected metrics = [
    { label: 'Active projects', value: '8', change: '+12%' },
    { label: 'Open tasks', value: '42', change: '-4%' },
    { label: 'In review', value: '11', change: '+3%' },
    { label: 'Overdue', value: '4', change: '-8%' },
  ];
  protected projects = [
    { initial: 'TF', name: 'TaskFlow SaaS', members: 12, tasks: 46, progress: 68 },
    { initial: 'MB', name: 'Mobile Banking', members: 8, tasks: 31, progress: 52 },
    { initial: 'PX', name: 'Payments Portal', members: 6, tasks: 24, progress: 81 },
  ];
  protected workload = [
    { name: 'Alice Martin', tasks: 9, load: 82 },
    { name: 'You', tasks: 7, load: 68 },
    { name: 'Sam Chen', tasks: 5, load: 48 },
  ];
}
