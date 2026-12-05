import { FormEvent, ReactNode, useState } from 'react';
import ClientWorkspace from './ClientWorkspace';

type ModuleName =
  | 'Dashboard'
  | 'Appraisal Requests'
  | 'Clients'
  | 'Vehicles'
  | 'Appraisals'
  | 'Inspections'
  | 'Comparables'
  | 'Valuations'
  | 'Reports'
  | 'Admin';

type IconName =
  | 'dashboard'
  | 'inbox'
  | 'clients'
  | 'vehicle'
  | 'clipboard'
  | 'inspection'
  | 'compare'
  | 'valuation'
  | 'report'
  | 'settings'
  | 'check'
  | 'arrow'
  | 'plus'
  | 'clock'
  | 'alert'
  | 'menu';

const modules: { name: ModuleName; icon: IconName }[] = [
  { name: 'Dashboard', icon: 'dashboard' },
  { name: 'Clients', icon: 'clients' },
  { name: 'Vehicles', icon: 'vehicle' },
  { name: 'Appraisal Requests', icon: 'inbox' },
  { name: 'Appraisals', icon: 'clipboard' },
  { name: 'Inspections', icon: 'inspection' },
  { name: 'Comparables', icon: 'compare' },
  { name: 'Valuations', icon: 'valuation' },
  { name: 'Reports', icon: 'report' },
  { name: 'Admin', icon: 'settings' },
];

const moduleCopy: Record<ModuleName, string> = {
  Dashboard: 'Unified workspace for intake, inspection, valuation, and reporting.',
  'Appraisal Requests': 'Review and manage incoming appraisal requests.',
  Clients: 'Manage client profiles and contact information.',
  Vehicles: 'Browse and manage vehicles in the appraisal pipeline.',
  Appraisals: 'Start a new appraisal or open an existing appraisal record.',
  Inspections: 'Track vehicle inspection progress and findings.',
  Comparables: 'Research comparable vehicles and market evidence.',
  Valuations: 'Build and review supported vehicle valuations.',
  Reports: 'Generate and manage completed appraisal reports.',
  Admin: 'Manage users, settings, and system configuration.',
};

function Icon({ name, size = 20 }: { name: IconName; size?: number }) {
  const paths: Record<IconName, ReactNode> = {
    dashboard: (
      <>
        <rect x="3" y="3" width="7" height="7" rx="1" />
        <rect x="14" y="3" width="7" height="7" rx="1" />
        <rect x="3" y="14" width="7" height="7" rx="1" />
        <rect x="14" y="14" width="7" height="7" rx="1" />
      </>
    ),
    inbox: (
      <>
        <path d="M4 5h16v14H4z" />
        <path d="M4 14h4l2 3h4l2-3h4" />
      </>
    ),
    clients: (
      <>
        <circle cx="9" cy="8" r="3" />
        <path d="M3.5 19c.4-3.6 2.2-5.5 5.5-5.5s5.1 1.9 5.5 5.5" />
        <path d="M15 5.5a3 3 0 0 1 0 5.5M16 13.5c2.8.3 4.2 2.1 4.5 5" />
      </>
    ),
    vehicle: (
      <>
        <path d="m3 15 1.7-5.2A2.5 2.5 0 0 1 7.1 8h9.8a2.5 2.5 0 0 1 2.4 1.8L21 15v4h-3v-2H6v2H3z" />
        <path d="M5 14h14M7 11h10" />
      </>
    ),
    clipboard: (
      <>
        <rect x="5" y="4" width="14" height="17" rx="2" />
        <path d="M9 4V2h6v2M9 10h6M9 14h6M9 18h4" />
      </>
    ),
    inspection: (
      <>
        <circle cx="10.5" cy="10.5" r="6.5" />
        <path d="m15.5 15.5 5 5M8 10.5l1.7 1.7 3.7-4" />
      </>
    ),
    compare: (
      <>
        <path d="M7 3v18M17 3v18M3 7l4-4 4 4M13 17l4 4 4-4" />
      </>
    ),
    valuation: (
      <>
        <circle cx="12" cy="12" r="9" />
        <path d="M15 8.5c-.8-.7-1.7-1-3-1-1.7 0-3 .8-3 2s1.1 1.8 3 2.2 3 .9 3 2.2-1.3 2.3-3 2.3c-1.3 0-2.4-.4-3.2-1.2M12 5.5v13" />
      </>
    ),
    report: (
      <>
        <path d="M6 3h9l4 4v14H6z" />
        <path d="M15 3v5h4M9 12h6M9 16h6" />
      </>
    ),
    settings: (
      <>
        <circle cx="12" cy="12" r="3" />
        <path d="M19.4 15a1.7 1.7 0 0 0 .3 1.9l.1.1-2.8 2.8-.1-.1a1.7 1.7 0 0 0-1.9-.3 1.7 1.7 0 0 0-1 1.6v.2h-4V21a1.7 1.7 0 0 0-1-1.6 1.7 1.7 0 0 0-1.9.3l-.1.1L4.2 17l.1-.1a1.7 1.7 0 0 0 .3-1.9A1.7 1.7 0 0 0 3 14H2.8v-4H3a1.7 1.7 0 0 0 1.6-1 1.7 1.7 0 0 0-.3-1.9L4.2 7 7 4.2l.1.1A1.7 1.7 0 0 0 9 4.6a1.7 1.7 0 0 0 1-1.6v-.2h4V3a1.7 1.7 0 0 0 1 1.6 1.7 1.7 0 0 0 1.9-.3l.1-.1L19.8 7l-.1.1a1.7 1.7 0 0 0-.3 1.9 1.7 1.7 0 0 0 1.6 1h.2v4H21a1.7 1.7 0 0 0-1.6 1Z" />
      </>
    ),
    check: <path d="m5 12 4.2 4.2L19 6.5" />,
    arrow: <path d="M5 12h14m-5-5 5 5-5 5" />,
    plus: <path d="M12 5v14M5 12h14" />,
    clock: (
      <>
        <circle cx="12" cy="12" r="9" />
        <path d="M12 7v5l3.5 2" />
      </>
    ),
    alert: (
      <>
        <path d="M12 3 2.8 20h18.4z" />
        <path d="M12 9v5M12 17v.2" />
      </>
    ),
    menu: <path d="M4 7h16M4 12h16M4 17h16" />,
  };

  return (
    <svg
      width={size}
      height={size}
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.7"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      {paths[name]}
    </svg>
  );
}

function Dashboard({ onNavigate }: { onNavigate: (module: ModuleName) => void }) {
  const pipeline = [
    { label: 'New requests', value: '12', tone: 'blue' },
    { label: 'In appraisal', value: '8', tone: 'gold' },
    { label: 'In inspection', value: '5', tone: 'violet' },
    { label: 'Ready for report', value: '3', tone: 'green' },
  ];

  return (
    <div className="workspace dashboard-workspace">
      <section className="welcome-row">
        <div>
          <p className="eyebrow">MONDAY, MARCH 17</p>
          <h2>Good morning, Alex.</h2>
          <p>Here’s what needs your attention across the appraisal pipeline.</p>
        </div>
        <button className="primary-button" onClick={() => onNavigate('Appraisals')}>
          <Icon name="plus" size={18} />
          New appraisal
        </button>
      </section>

      <section className="metric-grid" aria-label="Pipeline summary">
        {pipeline.map((item) => (
          <button className="metric-card" key={item.label} onClick={() => onNavigate(item.label === 'New requests' ? 'Appraisal Requests' : 'Appraisals')}>
            <span className={`metric-mark ${item.tone}`} />
            <span className="metric-copy">
              <strong>{item.value}</strong>
              <span>{item.label}</span>
            </span>
            <Icon name="arrow" size={18} />
          </button>
        ))}
      </section>

      <div className="dashboard-grid">
        <section className="panel-card activity-card">
          <div className="section-heading">
            <div>
              <h3>Active appraisals</h3>
              <p>Recently updated work in progress</p>
            </div>
            <button className="text-button" onClick={() => onNavigate('Appraisals')}>View all <Icon name="arrow" size={15} /></button>
          </div>
          <div className="appraisal-list">
            <button className="appraisal-row">
              <span className="vehicle-thumb rust">K10</span>
              <span className="vehicle-info"><strong>1970 Chevrolet K10</strong><small>APP-2025-0048 · Jordan Patel</small></span>
              <span className="stage-chip inspection-chip">Inspection</span>
              <span className="updated">Updated 18m ago</span>
              <Icon name="arrow" size={17} />
            </button>
            <button className="appraisal-row">
              <span className="vehicle-thumb navy">911</span>
              <span className="vehicle-info"><strong>1987 Porsche 911 Carrera</strong><small>APP-2025-0044 · Apex Motorworks</small></span>
              <span className="stage-chip valuation-chip">Valuation</span>
              <span className="updated">Updated 2h ago</span>
              <Icon name="arrow" size={17} />
            </button>
            <button className="appraisal-row">
              <span className="vehicle-thumb olive">FJ</span>
              <span className="vehicle-info"><strong>1967 Toyota Land Cruiser FJ40</strong><small>APP-2025-0041 · Avery Chen</small></span>
              <span className="stage-chip draft-chip">Draft</span>
              <span className="updated">Updated yesterday</span>
              <Icon name="arrow" size={17} />
            </button>
          </div>
        </section>

        <aside className="panel-card attention-card">
          <div className="section-heading">
            <div>
              <h3>Needs attention</h3>
              <p>Items waiting on you</p>
            </div>
            <span className="count-badge">4</span>
          </div>
          <div className="attention-list">
            <button><span className="attention-icon amber"><Icon name="clock" size={18} /></span><span><strong>2 requests unassigned</strong><small>Oldest received 2 days ago</small></span><Icon name="arrow" size={16} /></button>
            <button><span className="attention-icon red"><Icon name="alert" size={18} /></span><span><strong>Inspection overdue</strong><small>1969 Ford Mustang Boss 302</small></span><Icon name="arrow" size={16} /></button>
            <button><span className="attention-icon blue"><Icon name="clipboard" size={18} /></span><span><strong>2 reports await review</strong><small>Ready for final approval</small></span><Icon name="arrow" size={16} /></button>
          </div>
        </aside>
      </div>
    </div>
  );
}

function AppraisalsHome() {
  const [message, setMessage] = useState('');

  function submit(event: FormEvent<HTMLFormElement>, action: string) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const id = String(form.get('id') ?? '').trim();
    const isGuid = /^[0-9a-f]{8}-[0-9a-f]{4}-[1-5][0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/i.test(id);
    setMessage(isGuid ? `${action} workspace is ready to load.` : 'Enter a valid non-empty GUID to continue.');
  }

  return (
    <div className="workspace appraisal-home">
      <div className="content-intro">
        <p className="eyebrow">APPRAISAL WORKSPACE</p>
        <h2>Open or create an appraisal</h2>
        <p>Continue an existing record by identifier, or start a new appraisal from a subject vehicle.</p>
      </div>
      {message && <div className={`form-message ${message.startsWith('Enter') ? 'error' : ''}`}>{message}</div>}
      <div className="appraisal-cards">
        <form className="action-card" onSubmit={(event) => submit(event, 'Appraisal')}>
          <span className="card-icon"><Icon name="clipboard" size={22} /></span>
          <h3>Open existing appraisal</h3>
          <p>Enter an appraisal GUID to load the workspace for an existing appraisal record.</p>
          <label htmlFor="appraisal-id">Appraisal ID</label>
          <input id="appraisal-id" name="id" placeholder="00000000-0000-0000-0000-000000000000" />
          <button className="primary-button" type="submit">Open appraisal <Icon name="arrow" size={17} /></button>
        </form>
        <form className="action-card" onSubmit={(event) => submit(event, 'New appraisal')}>
          <span className="card-icon"><Icon name="plus" size={22} /></span>
          <h3>Create new appraisal</h3>
          <p>Enter the subject vehicle GUID to create a new appraisal and open its workspace.</p>
          <label htmlFor="vehicle-id">Vehicle ID</label>
          <input id="vehicle-id" name="id" placeholder="00000000-0000-0000-0000-000000000000" />
          <button className="primary-button" type="submit">Create appraisal <Icon name="arrow" size={17} /></button>
        </form>
      </div>
      <div className="module-note">
        <Icon name="alert" size={19} />
        <div><strong>Module note</strong><p>The appraisal workspace opens after a concrete appraisal context exists.</p></div>
      </div>
    </div>
  );
}

function ModulePlaceholder({ module }: { module: ModuleName }) {
  const item = modules.find((entry) => entry.name === module)!;
  const comingSoon = ['Comparables', 'Valuations', 'Reports', 'Admin'].includes(module);
  return (
    <div className="workspace placeholder-workspace">
      <div className="placeholder-icon"><Icon name={item.icon} size={30} /></div>
      <p className="eyebrow">{comingSoon ? 'COMING SOON' : 'WORKSPACE'}</p>
      <h2>{module}</h2>
      <p>{moduleCopy[module]}</p>
      {!comingSoon && <button className="primary-button">Open {module.toLowerCase()} workspace <Icon name="arrow" size={17} /></button>}
    </div>
  );
}

export default function App() {
  const [activeModule, setActiveModule] = useState<ModuleName>('Dashboard');
  const [navOpen, setNavOpen] = useState(false);

  function navigate(module: ModuleName) {
    setActiveModule(module);
    setNavOpen(false);
  }

  return (
    <div className="main-shell">
      <aside className={`sidebar ${navOpen ? 'open' : ''}`}>
        <div className="brand">
          <div className="brand-mark"><span>1</span></div>
          <div><strong>ONE</strong><span>CLASSICS</span></div>
          <small>NEXUS</small>
        </div>
        <nav className="main-nav" aria-label="Primary navigation">
          <span className="nav-label">WORKSPACE</span>
          {modules.slice(0, 6).map((item) => (
            <button className={activeModule === item.name ? 'active' : ''} key={item.name} onClick={() => navigate(item.name)}>
              <Icon name={item.icon} size={19} /><span>{item.name}</span>
              {item.name === 'Appraisal Requests' && <b>12</b>}
            </button>
          ))}
          <span className="nav-label nav-label-secondary">TOOLS</span>
          {modules.slice(6).map((item) => (
            <button className={activeModule === item.name ? 'active' : ''} key={item.name} onClick={() => navigate(item.name)}>
              <Icon name={item.icon} size={19} /><span>{item.name}</span>
            </button>
          ))}
        </nav>
        <div className="context-card">
          <span>CURRENT CONTEXT</span>
          <strong>1970 Chevrolet K10</strong>
          <p>Inspection 7 of 12 systems complete</p>
          <div className="progress"><i /></div>
        </div>
        <div className="user-card">
          <button aria-label="Open account settings"><Icon name="settings" size={17} /></button>
        </div>
      </aside>

      {navOpen && <button className="nav-scrim" aria-label="Close navigation" onClick={() => setNavOpen(false)} />}

      <main className="shell-content">
        <header className="shell-header">
          <button className="menu-button" aria-label="Open navigation" onClick={() => setNavOpen(true)}><Icon name="menu" /></button>
          <div className="header-title">
            <span>ONE CLASSICS / {activeModule.toUpperCase()}</span>
            <h1>{activeModule}</h1>
            <p>{moduleCopy[activeModule]}</p>
          </div>
          <div className="header-status">
            <div className="status-indicators">
              <span className="saved-state"><Icon name="check" size={16} /> All changes saved</span>
              <span className="api-state"><i /> API connected</span>
            </div>
            <div className="header-user">
              <strong>Alex Dawson</strong>
              <span aria-hidden="true">·</span>
              <small>UI / UX Designer</small>
              <span className="avatar header-avatar">AD</span>
            </div>
          </div>
        </header>

        <div className="page-host">
          {activeModule === 'Dashboard' && <Dashboard onNavigate={navigate} />}
          {activeModule === 'Clients' && <ClientWorkspace />}
          {activeModule === 'Appraisals' && <AppraisalsHome />}
          {activeModule !== 'Dashboard' && activeModule !== 'Clients' && activeModule !== 'Appraisals' && <ModulePlaceholder module={activeModule} />}
        </div>
      </main>
    </div>
  );
}
