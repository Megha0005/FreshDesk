// help.ts — the HELP CENTER: search and read help articles. Staff can also add, edit and delete them.
// Calls: GET /api/articles?search=&category=  ·  GET /api/articles/categories  ·  GET /api/articles/3 (adds a view)
//        POST / PUT /api/articles (Agent, Admin)  ·  DELETE /api/articles/3 (Admin)
// Service: Knowledge.Api (via the gateway).

import { Component, inject, input, signal, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService, Article, errorText } from '../api.service';

@Component({
  selector: 'app-help',
  imports: [FormsModule, RouterLink],
  template: `
    <div class="title-row">
      <h2>Help Center</h2>
      @if (api.isStaff() && !showForm()) {
        <button (click)="startNew()">+ New article</button>
      }
    </div>
    <p [class]="isError() ? 'error' : 'message'">{{ message() }}</p>

    @if (showForm()) {
      <!-- Staff: write or edit an article -->
      <form class="card" (ngSubmit)="save()">
        <h3>{{ form.id ? 'Edit article' : 'New article' }}</h3>
        <div class="row">
          <label class="grow">Title <input name="title" [(ngModel)]="form.title" required /></label>
          <label>Category
            <input name="category" [(ngModel)]="form.category" list="cats" required />
            <datalist id="cats">@for (c of categories(); track c) { <option [value]="c"></option> }</datalist>
          </label>
        </div>
        <label>Short summary (one line) <input name="summary" [(ngModel)]="form.summary" /></label>
        <label>Answer <textarea name="body" [(ngModel)]="form.body" rows="7" required></textarea></label>
        <div class="row">
          <button type="submit">Save article</button>
          <button type="button" class="light" (click)="showForm.set(false)">Cancel</button>
        </div>
      </form>
    }

    @if (selected(); as a) {
      <!-- One article, full text -->
      <div class="card article-view">
        <div><button class="light small" (click)="selected.set(null)">← All articles</button></div>
        <span class="badge cat">{{ a.category }}</span>
        <h2>{{ a.title }}</h2>
        <p class="hint">By {{ a.createdBy }} · {{ a.views }} {{ a.views === 1 ? 'view' : 'views' }}</p>
        <div class="article-body">{{ a.body }}</div>
        <div class="row">
          @if (!api.isStaff()) {
            <span class="hint">Still stuck?</span>
            <a class="button small" routerLink="/my-tickets">Raise a ticket</a>
          }
          @if (api.isStaff()) {
            <button class="small" (click)="startEdit(a)">Edit</button>
          }
          @if (api.role() === 'Admin') {
            <button class="small danger" (click)="remove(a)">Delete</button>
          }
        </div>
      </div>
    } @else {
      <!-- Search + categories + list -->
      <div class="help-header">
        <input class="search-big" name="search" [(ngModel)]="search" (ngModelChange)="load()"
               placeholder="🔍  Search help articles... e.g., password, billing, login" />
      </div>
      <div class="chips">
        <button class="chip" [class.active]="category === ''" (click)="pick('')">All Articles</button>
        @for (c of categories(); track c) {
          <button class="chip" [class.active]="category === c" (click)="pick(c)">{{ c }}</button>
        }
      </div>
      <div class="articles">
        @for (a of articles(); track a.id) {
          <a class="article" (click)="view(a.id)">
            <span class="badge cat">{{ a.category }}</span>
            <h3>{{ a.title }}</h3>
            <p>{{ a.summary }}</p>
            <div class="article-footer">
              <small class="hint">👁 {{ a.views }} {{ a.views === 1 ? 'view' : 'views' }}</small>
              <small class="hint">By {{ a.createdBy }}</small>
            </div>
          </a>
        } @empty {
          <div class="empty-search">
            <div class="empty-icon">🔍</div>
            <h3>No articles found</h3>
            <p>Try different keywords or <a routerLink="/my-tickets">raise a ticket</a> for personalized help.</p>
          </div>
        }
      </div>
    }
  `,
  styles: [`
    :host {
      display: block;
    }

    .help-header {
      margin-bottom: 20px;
      animation: fadeIn 0.3s ease-out;
    }

    .articles {
      animation: fadeIn 0.3s ease-out;
    }

    .article-footer {
      display: flex;
      gap: 12px;
      margin-top: 8px;
      flex-wrap: wrap;
    }

    .empty-search {
      grid-column: 1 / -1;
      text-align: center;
      padding: 60px 24px;
      background: var(--surface-muted);
      border-radius: var(--radius-lg);
    }

    .empty-icon {
      font-size: 48px;
      margin-bottom: 12px;
    }

    .empty-search h3 {
      margin: 12px 0 8px;
    }

    .empty-search p {
      color: var(--text-secondary);
      margin: 0;
    }

    .empty-search a {
      color: var(--brand);
      font-weight: 600;
    }
  `]
})
export class HelpPage implements OnInit {
  api = inject(ApiService);
  open = input<string>('');          // /help?open=3 opens article 3 (used by "suggested articles")
  articles = signal<Article[]>([]);
  categories = signal<string[]>([]);
  selected = signal<Article | null>(null);
  showForm = signal(false);
  message = signal('');
  isError = signal(false);
  search = '';
  category = '';
  form: Partial<Article> = {};

  ngOnInit() {
    this.api.getCategories().subscribe(list => this.categories.set(list));
    this.load();
    const id = Number(this.open());
    if (id) this.view(id);
  }

  load() {
    this.api.getArticles(this.search, this.category).subscribe({
      next: list => this.articles.set(list),
      error: err => this.show(errorText(err), true)
    });
  }

  pick(category: string) {
    this.category = category;
    this.load();
  }

  view(id: number) {
    this.api.getArticle(id).subscribe({
      next: a => this.selected.set(a),
      error: err => this.show(errorText(err), true)
    });
  }

  // ---------- staff only ----------
  startNew() {
    this.form = { title: '', category: this.category || 'General', summary: '', body: '' };
    this.selected.set(null);
    this.showForm.set(true);
  }

  startEdit(a: Article) {
    this.form = { ...a };
    this.showForm.set(true);
  }

  save() {
    const request = this.form.id
      ? this.api.updateArticle(this.form as Article)
      : this.api.createArticle(this.form);
    request.subscribe({
      next: () => {
        this.show('Article saved.', false);
        this.showForm.set(false);
        this.selected.set(null);
        this.refresh();
      },
      error: err => this.show(errorText(err), true)
    });
  }

  remove(a: Article) {
    if (!confirm(`Delete "${a.title}"?`)) return;
    this.api.deleteArticle(a.id).subscribe({
      next: () => { this.selected.set(null); this.show('Article deleted.', false); this.refresh(); },
      error: err => this.show(errorText(err), true)
    });
  }

  private refresh() {
    this.api.getCategories().subscribe(list => this.categories.set(list));
    this.load();
  }

  private show(text: string, error: boolean) {
    this.message.set(text);
    this.isError.set(error);
  }
}
