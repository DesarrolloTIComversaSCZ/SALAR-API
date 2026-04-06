import logo from './logo.svg';
import './css/App.css';
import { Home } from './view/Home';
import { PersonasNoMarcan } from './view/PersonasNoMarcan';
import { ExclusionHrsExtrasMujer } from './view/ExclusionHrsExtrasMujer';
import { BrowserRouter, Route, Routes, NavLink } from 'react-router-dom';

function App() {
    return (
        <BrowserRouter>

            <div className="" style={{ marginTop: 20, marginLeft: 20, marginRight: 20 }}>
                {/*<h3 className="d-flex justify-content-center m-3">*/}

                {/*</h3>*/}
                <nav class="navbar navbar-expand-lg " style={{ backgroundColor: 'lightblue' }}>
                    <div class="container-fluid">
                        <a class="navbar-brand"  href="/home" style={{ color: 'black'}} >LISTA ASISTENCIA PERSONAL</a>
                        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarSupportedContent" aria-controls="navbarSupportedContent" aria-expanded="false" aria-label="Toggle navigation">
                            <span class="navbar-toggler-icon"></span>
                        </button>
                        <div class="collapse navbar-collapse text-center" id="navbarSupportedContent">
                            <ul class="navbar-nav me-auto mb-2 mb-lg-0">
                                {/*<li class="nav-item">*/}
                                {/*    <NavLink className="nav-link active btn btn-outline-success me-2" to="/home">*/}
                                {/*        Personal*/}
                                {/*    </NavLink>*/}
                                {/*</li>*/}
                                <div style={{ paddingRight: 20 }} />
                                <li class="nav-item">
                                    <NavLink className="nav-link active btn btn-outline-primary me-2" to="/personasnomarcan">
                                        Personas No Marcan
                                    </NavLink>
                                </li>
                                <div style={{ paddingRight: 20 }} />
                                <li class="nav-item">
                                    <NavLink className="nav-link active btn btn-outline-primary me-2" to="/exclusionhrsextrasmujer">
                                        Exclusion Hrs Extras Mujer
                                    </NavLink>
                                </li>

                            </ul>

                        </div>
                    </div>
                </nav>
                <Routes>
                    <Route path='/home' element={<Home />} />
                    <Route path='/personasnomarcan' element={<PersonasNoMarcan />} />
                    <Route path='/exclusionhrsextrasmujer' element={<ExclusionHrsExtrasMujer />} />
                </Routes>
            </div>
        </BrowserRouter>
    );
}

export default App;
