import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../../environments/environment';
import { CicloOpcion } from '../models/ciclo-opcion.model';
import { GrupoOpcion } from '../models/grupo-opcion.model';
import { InformacionGrupo } from '../models/informacion-grupo.model';

/**
 * Servicio (Model): habla con la API para la pantalla Información de grupos del Director.
 * La URL base sale de environment.apiUrl y el token de la sesión lo agrega el interceptor.
 */
@Injectable({ providedIn: 'root' })
export class InformacionGruposService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/director`;

  /** Todos los ciclos: llenan la primera lista desplegable. */
  ciclos(): Observable<CicloOpcion[]> {
    return this.http.get<CicloOpcion[]>(`${this.base}/ciclos`);
  }

  /** Grupos del ciclo elegido: llenan la segunda lista desplegable. */
  grupos(cicloId: number): Observable<GrupoOpcion[]> {
    return this.http.get<GrupoOpcion[]>(`${this.base}/ciclos/${cicloId}/grupos`);
  }

  /** Materias, alumnos y calificaciones por bimestre del grupo. */
  informacion(grupoId: number): Observable<InformacionGrupo> {
    return this.http.get<InformacionGrupo>(`${this.base}/grupos/${grupoId}/informacion`);
  }
}
