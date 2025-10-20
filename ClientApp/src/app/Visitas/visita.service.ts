import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class VisitaService {
  private apiUrl = 'https://localhost:7180/api/Visita'; // Ajusta el puerto según tu backend

  constructor(private http: HttpClient) { }

  registrarVisita(visita: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/registrar`, visita);
  }
}
