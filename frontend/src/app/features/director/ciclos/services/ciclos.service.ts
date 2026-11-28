import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../../environments/environment';
import { Ciclo } from '../models/ciclo.model';
import { CicloLista } from '../models/ciclo-lista.model';
import { DocenteOpcion } from '../models/docente-opcion.model';
import { EstadoCiclo } from '../models/estado-ciclo.model';
import { GrupoCiclo } from '../models/grupo-ciclo.model';
import { ModificarCiclo } from '../models/modificar-ciclo.model';
import { NuevoCiclo } from '../models/nuevo-ciclo.model';
import { NuevoCicloResponse } from '../models/nuevo-ciclo-response.model';

/**
 * Servicio (Model): habla con la API de ciclos escolares del Director. No tiene lógica de pantalla.
 * La URL base sale de environment.apiUrl y el token de la sesión lo agrega el interceptor.
 */
@Injectable({ providedIn: 'root' })
export class CiclosService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/director/ciclos`;

  /** Lista de ciclos. Los dos filtros son opcionales: si vienen vacíos no se envían. */
  listar(busqueda = '', estado: EstadoCiclo | '' = ''): Observable<CicloLista[]> {
    let params = new HttpParams();
    if (busqueda.trim()) params = params.set('busqueda', busqueda.trim());
    if (estado) params = params.set('estado', estado);
    return this.http.get<CicloLista[]>(this.base, { params });
  }

  /** Detalle de un ciclo, con su descripción. */
  detalle(id: number): Observable<Ciclo> {
    return this.http.get<Ciclo>(`${this.base}/${id}`);
  }

  /** Crea un ciclo. Devuelve su id y cuántos grupos se copiaron del ciclo anterior. */
  crear(datos: NuevoCiclo): Observable<NuevoCicloResponse> {
    return this.http.post<NuevoCicloResponse>(this.base, datos);
  }

  /** Modifica fechas y descripción (204). Responde 409 si el ciclo ya está finalizado. */
  modificar(id: number, datos: ModificarCiclo): Observable<void> {
    return this.http.put<void>(`${this.base}/${id}`, datos);
  }

  /** Inicia el ciclo (204). Responde 409 si ya hay otro en curso. */
  iniciar(id: number): Observable<void> {
    return this.http.patch<void>(`${this.base}/${id}/iniciar`, null);
  }

  /** Finaliza el ciclo (204). Responde 409 si no está en curso. */
  finalizar(id: number): Observable<void> {
    return this.http.patch<void>(`${this.base}/${id}/finalizar`, null);
  }

  /** Grupos del ciclo con su docente asignado (profesor en null si está vacante). */
  grupos(cicloId: number): Observable<GrupoCiclo[]> {
    return this.http.get<GrupoCiclo[]>(`${this.base}/${cicloId}/grupos`);
  }

  /** Docentes activos, para la lista desplegable de asignación. */
  docentesActivos(): Observable<DocenteOpcion[]> {
    return this.http.get<DocenteOpcion[]>(`${environment.apiUrl}/director/docentes`, {
      params: { soloActivos: true },
    });
  }

  /** Asigna un docente a un grupo (204). 409 si el docente está de baja o el ciclo ya finalizó. */
  asignarDocente(grupoId: number, profesorId: number): Observable<void> {
    return this.http.put<void>(`${environment.apiUrl}/director/grupos/${grupoId}/docente`, { profesorId });
  }
}
