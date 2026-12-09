import { Component } from '@angular/core';
import { Auth } from './features/auth/auth';

@Component({
  selector: 'app-root',
  imports: [Auth],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {}