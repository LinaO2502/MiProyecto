import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-visita',
  templateUrl: './visita.component.html'
})
export class VisitaComponent {
  visita = {
    PacienteId: 0,
    MedicoId: 0,
    FechaVisita: '',
    Diagnostico: '',
    Tratamiento: ''
  };

  mensaje = '';

  constructor(private http: HttpClient) { }

  registrarVisita() {
    this.http.post('/api/visitas/registrar', this.visita)
      .subscribe({
        next: (res: any) => {
          this.mensaje = 'Visita registrada con éxito. ID: ' + res.newVisitaId;
        },
        error: err => {
          console.error(err);
          this.mensaje = 'Error al registrar la visita.';
        }
      });
  }
}
