import React, { Component, useMemo } from 'react';
import { variables } from '../Variables.js'
import DataTable from 'react-data-table-component';




const paginacionOpciones = {
    rowsPerPageText: 'Filas por Pagina',
    rangeSeparatorText: 'de',
    selectAllRowsItem: true,
    selectAllRowsItemText: 'Todos',
    paginationTotalRows: 50

}


export class Home extends Component {
    state = {

        pers: [],
        columnas: []
    }



    asignarColumnas = () => {




        const columnas = [
            {
                name: 'CODIGO',
                selector: 'codigoColaborador',
                sortable: true,
                grow: 1

            },
            {
                name: 'COLABORADOR',
                selector: 'colaborador',
                sortable: true,
                grow: 8
            },
            {
                name: 'SEXO',
                selector: 'sexo',
                sortable: true,
                grow: 1,
                center: true
            },
            {
                name: 'CODIGO REGIONAL',
                selector: 'codigoRegional',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'PERIODO',
                selector: 'periodo',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'HORAS FERIADO',
                selector: 'horasFeriado',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'HORAS RECARGO NOCTURNO',
                selector: 'horasRecargoNocturno',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'FALTAS',
                selector: 'faltas',
                sortable: true,
                grow: 2,
                center: true
            },
            {
                name: 'MULTAS',
                selector: 'multas',
                sortable: true,
                grow: 2,
                center: true
            },
            {
                name: 'HORAS EXTRAS MUJERES',
                selector: 'horasExtrasMujeres',
                sortable: true,
                grow: 4,
                center: true
            },
            {
                name: 'HORAS EXTRAS',
                selector: 'horasExtras',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'MINUTOS ATRASO',
                selector: 'minutosAtraso',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'MINUTOS ATRASO ABANDONO EQUIVALENTE A FALTAS',
                selector: 'minutosAtrasoAbandono',
                sortable: true,
                grow: 4,
                center: true
            },
            {
                name: 'APLICA DESCUENTO ATRASO',
                selector: 'aplicaDescuentoAtrasos',
                sortable: true,
                grow: 4,
                center: true
            },
            {
                name: 'TIEMPO PROGRAMADO',
                selector: 'tiempoProgramado',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'TIEMPO TRABAJADO EFECTIVO',
                selector: 'tiempoTrabajadoEfectivo',
                sortable: true,
                grow: 4,
                center: true
            },
            {
                name: 'COMENTARIO',
                selector: 'comentario',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'FECHA ESCRITURA',
                selector: 'fechaEscritura',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'ESTADO',
                selector: 'estado',
                sortable: true,
                grow: 2,
                center: true
            },
            {
                name: 'MENSAJE',
                selector: 'mensaje',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'TIEMPO DIAS TRABAJADO',
                selector: 'tiempoDiasTrabajado',
                sortable: true,
                grow: 3,
                center: true
            },
            {
                name: 'CODIGO USUARIO',
                selector: 'codigoUsuario',
                sortable: true,
                grow: 3,
                center: true
            }
        ];
        this.setState({ columnas: columnas });
    }
    refreshList() {
        fetch(variables.API_URL + 'tabla')
            .then(response => response.json())
            .then(data => {
                this.setState({ pers: data });
                this.setState({ copiapers: data });
            })
            .catch(error => {
                console.error(error);
                alert('Error al cargar los datos');
            });
    }
    componentDidMount() {
        this.refreshList();
        this.asignarColumnas();

    }
    render() {


        return (
            <div className="table">

                <DataTable
                    columns={this.state.columnas}
                    data={this.state.pers}

                    pagination
                    
                    paginationComponentOptions={paginacionOpciones}
                    fixedHeader="true"
                    responsive="true"
                    fixedHeaderScrollHeight="430px"
                    //SubHeaderComponent={subHeaderComponentMemo}
                    noDataComponent={<span>No se encontro ningun elemento</span>}
                />
            </div>
        );
    }
}