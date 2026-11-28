import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

/**
 * Pantalla provisional para las opciones del menú cuya pantalla real
 * todavía no existe. Cada bloque posterior reemplaza su ruta por la pantalla verdadera.
 */
@Component({
  selector: 'app-en-construccion',
  imports: [RouterLink],
  templateUrl: './en-construccion.html',
  styleUrl: './en-construccion.css'
})
export class EnConstruccion {}
