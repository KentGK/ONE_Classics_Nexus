import { FormEvent, ReactNode, useMemo, useState } from 'react';

type Client = {
  name: string;
  type: 'Individual' | 'Organization';
  status: 'Active' | 'Inactive' | 'Merged';
  firstName?: string;
  middleName?: string;
  lastName?: string;
  legalName?: string;
  organizationForm?: string;
  website?: string;
  email: string;
  phone: string;
  street: string;
  city: string;
  state: string;
  zip: string;
  since: string;
  updated: string;
};

type SortKey = 'name' | 'type' | 'status';
type ClientIcon = 'search' | 'plus' | 'down' | 'left' | 'right' | 'lock' | 'info' | 'merge' | 'close' | 'edit' | 'minus' | 'check';

type Contact = {
  id: string;
  firstName: string;
  lastName: string;
  displayName: string;
  title: string;
  department: string;
  email: string;
  phone: string;
  alternatePhone: string;
  preferredContactMethod: 'Email' | 'Phone' | 'SMS' | 'Mail' | 'Other';
  isPrimary: boolean;
  isActive: boolean;
  notes: string;
};

const clients: Client[] = [
  { name: 'Apex Motorworks', type: 'Organization', status: 'Active', legalName: 'Apex Motorworks', organizationForm: 'LLC', website: 'https://apexmotorworks.example', email: 'office@apexmotorworks.example', phone: '(313) 555-0142', street: '8400 Woodward Avenue', city: 'Detroit', state: 'MI', zip: '48202', since: 'Feb 18, 2021', updated: 'Mar 8, 2025 9:12 AM' },
  { name: 'Avery Chen', type: 'Individual', status: 'Inactive', firstName: 'Avery', lastName: 'Chen', email: 'avery.chen@example.com', phone: '(312) 555-0175', street: '1620 North State Street', city: 'Chicago', state: 'IL', zip: '60614', since: 'Sep 4, 2020', updated: 'Jan 22, 2025 2:30 PM' },
  { name: 'Blake Monroe', type: 'Individual', status: 'Active', firstName: 'Blake', middleName: 'James', lastName: 'Monroe', email: 'blake.monroe@example.com', phone: '(212) 555-0119', street: '55 West 74th Street', city: 'New York', state: 'NY', zip: '10023', since: 'Jun 12, 2023', updated: 'Mar 4, 2025 11:05 AM' },
  { name: 'Cameron Brooks', type: 'Individual', status: 'Merged', firstName: 'Cameron', lastName: 'Brooks', email: 'cameron.brooks@example.com', phone: '(248) 555-0171', street: '440 Chesterfield Avenue', city: 'Birmingham', state: 'MI', zip: '48009', since: 'Oct 14, 2020', updated: 'Feb 12, 2025 10:16 AM' },
  { name: 'Evergreen Classic Cars', type: 'Organization', status: 'Inactive', legalName: 'Evergreen Classic Cars', organizationForm: 'Corporation', website: 'https://evergreenclassics.example', email: 'sales@evergreenclassics.example', phone: '(248) 555-0164', street: '4275 Orchard Lake Road', city: 'West Bloomfield', state: 'MI', zip: '48323', since: 'Apr 29, 2018', updated: 'Oct 6, 2024 10:46 AM' },
  { name: 'Heritage Auto Collection', type: 'Organization', status: 'Active', legalName: 'Heritage Auto Collection', organizationForm: 'Corporation', website: 'https://heritageautocollection.com', email: 'info@heritageautocollection.com', phone: '(248) 555-0188', street: '1234 Heritage Drive', city: 'Birmingham', state: 'MI', zip: '48009', since: 'Jan 10, 2022', updated: 'Mar 12, 2025 10:24 AM' },
  { name: 'Jordan Patel', type: 'Individual', status: 'Active', firstName: 'Jordan', lastName: 'Patel', email: 'jordan.patel@example.com', phone: '(248) 555-0127', street: '718 Maple Avenue', city: 'Birmingham', state: 'MI', zip: '48009', since: 'Aug 15, 2022', updated: 'Mar 10, 2025 3:42 PM' },
  { name: 'Lakeside Auto Group', type: 'Organization', status: 'Inactive', legalName: 'Lakeside Auto Group', organizationForm: 'Partnership', website: 'https://lakesideautogroup.example', email: 'admin@lakesideautogroup.example', phone: '(231) 555-0153', street: '910 Shoreline Drive', city: 'Traverse City', state: 'MI', zip: '49684', since: 'May 21, 2020', updated: 'Feb 2, 2025 1:15 PM' },
  { name: 'Meridian Classics', type: 'Organization', status: 'Merged', legalName: 'Meridian Classics', organizationForm: 'LLC', website: 'https://meridianclassics.example', email: 'office@meridianclassics.example', phone: '(313) 555-0182', street: '2121 Jefferson Avenue', city: 'Detroit', state: 'MI', zip: '48207', since: 'Dec 5, 2019', updated: 'Jan 30, 2025 2:44 PM' },
  { name: 'Northstar Vehicle Storage', type: 'Organization', status: 'Active', legalName: 'Northstar Vehicle Storage', organizationForm: 'LLC', website: 'https://northstarstorage.example', email: 'concierge@northstarstorage.example', phone: '(616) 555-0190', street: '3000 Commerce Parkway', city: 'Grand Rapids', state: 'MI', zip: '49503', since: 'Jul 7, 2021', updated: 'Mar 11, 2025 8:38 AM' },
];

const heritageContacts: Contact[] = [
  { id: 'evelyn-parker', firstName: 'Evelyn', lastName: 'Parker', displayName: 'Evelyn Parker', title: 'Director of Operations', department: 'Operations', email: 'evelyn.parker@heritageautocollection.com', phone: '(248) 555-0188', alternatePhone: '', preferredContactMethod: 'Email', isPrimary: true, isActive: true, notes: 'Primary contact for scheduling, documentation, and routine collection communications.' },
  { id: 'daniel-kim', firstName: 'Daniel', lastName: 'Kim', displayName: 'Daniel Kim', title: 'Finance Manager', department: 'Finance', email: 'daniel.kim@heritageautocollection.com', phone: '(248) 555-0192', alternatePhone: '', preferredContactMethod: 'Phone', isPrimary: false, isActive: true, notes: 'Contact for invoices and payment coordination.' },
  { id: 'sarah-mitchell', firstName: 'Sarah', lastName: 'Mitchell', displayName: 'Sarah Mitchell', title: 'Marketing Manager', department: 'Marketing', email: 'sarah.mitchell@heritageautocollection.com', phone: '(248) 555-0193', alternatePhone: '', preferredContactMethod: 'Email', isPrimary: false, isActive: false, notes: '' },
];

const emptyContact = (): Contact => ({
  id: '',
  firstName: '',
  lastName: '',
  displayName: '',
  title: '',
  department: '',
  email: '',
  phone: '',
  alternatePhone: '',
  preferredContactMethod: 'Email',
  isPrimary: false,
  isActive: true,
  notes: '',
});

function Icon({ name, size = 18 }: { name: ClientIcon; size?: number }) {
  const paths: Record<ClientIcon, ReactNode> = {
    search: <><circle cx="10.5" cy="10.5" r="5.75" /><path d="m15 15 4.25 4.25" /></>,
    plus: <path d="M12 5v14M5 12h14" />,
    down: <path d="m7.5 9.5 4.5 4.5 4.5-4.5" />,
    left: <path d="m14.5 6.5-5 5.5 5 5.5" />,
    right: <path d="m9.5 6.5 5 5.5-5 5.5" />,
    lock: <><rect x="5" y="10" width="14" height="10" rx="1.5" /><path d="M8 10V7.7a4 4 0 0 1 8 0V10" /></>,
    info: <><circle cx="12" cy="12" r="9" /><path d="M12 10.5v6M12 7.4v.1" /></>,
    merge: <><path d="M5 6h2.5c3.5 0 3.25 6 7 6H19" /><path d="m16 9 3 3-3 3" /><path d="M5 18h2.5c2 0 2.6-2.1 3.4-3.8" /></>,
    close: <path d="m7 7 10 10m0-10L7 17" />,
    edit: <><path d="m4 20 4.2-1 10.9-10.9a2.1 2.1 0 0 0-3-3L5.2 16Z" /><path d="m14.7 6.5 3 3" /></>,
    minus: <path d="M5 12h14" />,
    check: <path d="m5.5 12.5 4 4 9-9" />,
  };
  return <svg width={size} height={size} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">{paths[name]}</svg>;
}

function Select({ children, value, onChange, disabled, label }: { children: ReactNode; value: string; onChange?: (value: string) => void; disabled?: boolean; label: string }) {
  return (
    <span className="cw-select">
      <select value={value} onChange={(event) => onChange?.(event.target.value)} disabled={disabled} aria-label={label}>{children}</select>
      <Icon name="down" size={15} />
    </span>
  );
}

export default function ClientWorkspace() {
  const [query, setQuery] = useState('');
  const [typeFilter, setTypeFilter] = useState('All');
  const [statusFilter, setStatusFilter] = useState('All');
  const [selectedName, setSelectedName] = useState('Heritage Auto Collection');
  const [activeTab, setActiveTab] = useState('Profile');
  const [creating, setCreating] = useState(false);
  const [newType, setNewType] = useState<'Individual' | 'Organization'>('Individual');
  const [sort, setSort] = useState<SortKey>('name');
  const [direction, setDirection] = useState<'asc' | 'desc'>('asc');
  const [saved, setSaved] = useState(false);
  const [contacts, setContacts] = useState<Record<string, Contact[]>>({ 'Heritage Auto Collection': heritageContacts });
  const [selectedContactId, setSelectedContactId] = useState('evelyn-parker');
  const [contactDraft, setContactDraft] = useState<Contact>(heritageContacts[0]);
  const [includeInactive, setIncludeInactive] = useState(false);
  const [addingContact, setAddingContact] = useState(false);

  const filtered = useMemo(() => clients
    .filter((client) => {
      const term = query.toLowerCase();
      return (client.name.toLowerCase().includes(term) || client.email.toLowerCase().includes(term))
        && (typeFilter === 'All' || client.type === typeFilter)
        && (statusFilter === 'All' || client.status === statusFilter);
    })
    .sort((a, b) => {
      const result = a[sort].localeCompare(b[sort]);
      return direction === 'asc' ? result : -result;
    }), [direction, query, sort, statusFilter, typeFilter]);

  const profile = clients.find((client) => client.name === selectedName) ?? clients[5];
  const displayedType = creating ? newType : profile.type;
  const organization = displayedType === 'Organization';

  function sortBy(key: SortKey) {
    if (sort === key) setDirection((current) => current === 'asc' ? 'desc' : 'asc');
    else { setSort(key); setDirection('asc'); }
  }

  function selectClient(name: string) {
    setSelectedName(name);
    setCreating(false);
    setActiveTab('Profile');
    setSaved(false);
    const firstContact = contacts[name]?.find((contact) => contact.isActive) ?? contacts[name]?.[0];
    setSelectedContactId(firstContact?.id ?? '');
    setContactDraft(firstContact ?? emptyContact());
    setAddingContact(false);
  }

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (activeTab === 'Contacts') {
      const contactId = addingContact ? `${Date.now()}` : contactDraft.id;
      const normalized = { ...contactDraft, id: contactId, displayName: `${contactDraft.firstName} ${contactDraft.lastName}`.trim() };
      setContacts((current) => {
        const existing = current[selectedName] ?? [];
        const next = addingContact
          ? [...existing, normalized]
          : existing.map((contact) => contact.id === selectedContactId ? normalized : contact);
        if (normalized.isPrimary) {
          return { ...current, [selectedName]: next.map((contact) => ({ ...contact, isPrimary: contact.id === contactId })) };
        }
        return { ...current, [selectedName]: next };
      });
      if (addingContact) {
        setSelectedContactId(contactId);
        setContactDraft(normalized);
        setAddingContact(false);
      }
    }
    setSaved(true);
    window.setTimeout(() => setSaved(false), 3000);
  }

  return (
    <form id="ClientsWorkspaceForm" className="client-workspace" aria-label="Client workspace" onSubmit={submit}>
      <header id="pnlHeader" className="cw-workspace-header">
        <div id="lblTitle">
          <span>CLIENT MANAGEMENT</span>
          <h1>Clients Workspace</h1>
          <p>Manage client records, contacts, and account history.</p>
        </div>
        <button id="btnCreateClient" className="cw-create" type="button" onClick={() => { setCreating(true); setNewType('Individual'); setActiveTab('Profile'); }}>
          <Icon name="plus" size={17} />Create client
        </button>
      </header>

      <div id="splWorkspace" className="cw-split-workspace">
      <aside id="pnlClientList" className="cw-list-pane">
        <div className="cw-tools">
          <div className="cw-tools-title"><div><span>CLIENT DIRECTORY</span><h2>All clients</h2></div><b>{clients.length}</b></div>
          <label id="txtSearch" className="cw-search"><Icon name="search" size={18} /><input value={query} onChange={(event) => setQuery(event.target.value)} placeholder="Search name or email..." /></label>
          <div className="cw-filters">
            <label><span>Client type</span><Select value={typeFilter} onChange={setTypeFilter} label="Client type filter"><option>All</option><option>Individual</option><option>Organization</option></Select></label>
            <label id="cboStatus"><span>Status</span><Select value={statusFilter} onChange={setStatusFilter} label="Status filter"><option>All</option><option>Active</option><option>Inactive</option><option>Merged</option></Select></label>
          </div>
        </div>

        <div id="dgvClients" className="cw-table">
          <div className="cw-table-head">
            {([['name', 'Name'], ['type', 'Type'], ['status', 'Status']] as [SortKey, string][]).map(([key, label]) => (
              <button type="button" className={sort === key ? 'sorted' : ''} key={key} onClick={() => sortBy(key)}>{label}<i className={sort === key && direction === 'desc' ? 'down' : ''} /></button>
            ))}
          </div>
          <div className="cw-table-body">
            {filtered.map((client) => (
              <button type="button" className={`cw-client-row ${!creating && selectedName === client.name ? 'selected' : ''}`} key={client.name} onClick={() => selectClient(client.name)}>
                <span>{client.name}</span><span>{client.type}</span>
                <span>{client.status === 'Merged' ? <Icon name="merge" size={14} /> : <i className={client.status.toLowerCase()} />}{client.status}</span>
              </button>
            ))}
            {!filtered.length && <p className="cw-empty">No clients match your filters.</p>}
          </div>
        </div>
        <footer id="pnlPagination" className="cw-pagination">
          <button aria-label="Previous page"><Icon name="left" size={14} /></button>
          <button className="current">1</button><button>2</button><button>3</button>
          <button aria-label="Next page"><Icon name="right" size={14} /></button>
          <span>1–10 of {clients.length}</span>
        </footer>
      </aside>

      <section id="pnlClientDetails" className="cw-profile-pane">
        <div className="cw-profile-scroll">
          <header id="pnlClientSummary" className="cw-profile-header">
            <div><span className="cw-kicker">{creating ? 'NEW CLIENT RECORD' : 'CLIENT PROFILE'}</span><h2>{creating ? 'New Client' : profile.name}</h2><div className="cw-meta"><span>{displayedType}</span><i /><strong className={creating ? 'new' : profile.status.toLowerCase()}>{creating ? 'New' : profile.status}</strong></div></div>
            <dl><div><dt>Client since</dt><dd>{creating ? 'Not yet created' : profile.since}</dd></div><div><dt>Last updated</dt><dd>{creating ? 'Not yet saved' : profile.updated}</dd></div></dl>
          </header>

          <div id="tabClientDetails">
          <nav className="cw-tabs" aria-label="Client detail sections">
            {['Profile', 'Contacts', 'History'].map((tab) => <button type="button" className={activeTab === tab ? 'active' : ''} key={tab} onClick={() => {
              setActiveTab(tab);
              if (tab === 'Contacts') {
                const firstContact = contacts[selectedName]?.find((contact) => contact.isActive) ?? contacts[selectedName]?.[0];
                setSelectedContactId(firstContact?.id ?? '');
                setContactDraft(firstContact ?? emptyContact());
                setAddingContact(false);
              }
            }}>{tab}</button>)}
          </nav>

          {activeTab === 'Profile' ? (
            <div id="tabProfile" className="cw-form" key={creating ? `new-${newType}` : selectedName}>
              <div className="cw-type-row">
                <label>Client type <b>*</b></label>
                <Select value={displayedType} disabled={!creating} label="Client type" onChange={(value) => setNewType(value as 'Individual' | 'Organization')}><option>Individual</option><option>Organization</option></Select>
                {creating ? <span className="cw-lock-spacer" aria-hidden="true" /> : <Icon name="lock" size={17} />}
                <p>Client type is set at creation and cannot be changed.</p>
              </div>

              <FormSection title="Identity">
                {organization ? <>
                  <Field label="Legal name" required><input defaultValue={creating ? '' : profile.legalName} required /></Field>
                  <Field label="Display name" hint="Optional. Used in lists and communications."><input defaultValue={creating ? '' : profile.name} /></Field>
                  <Field label="Organization form"><Select value={creating ? 'Corporation' : profile.organizationForm ?? 'Corporation'} label="Organization form"><option>Corporation</option><option>LLC</option><option>Partnership</option><option>Nonprofit</option></Select></Field>
                  <Field label="Website" hint="Optional."><input type="url" defaultValue={creating ? '' : profile.website} /></Field>
                </> : <>
                  <Field label="First name" required><input defaultValue={creating ? '' : profile.firstName} required /></Field>
                  <Field label="Middle name"><input defaultValue={creating ? '' : profile.middleName} /></Field>
                  <Field label="Last name" required><input defaultValue={creating ? '' : profile.lastName} required /></Field>
                  <Field label="Display name" hint="This is how the client appears in lists and communications."><input defaultValue={creating ? '' : profile.name} /></Field>
                </>}
              </FormSection>

              <FormSection title="Communication">
                <Field label="Email" required><input type="email" defaultValue={creating ? '' : profile.email} required /></Field>
                <Field label="Phone" required><input type="tel" defaultValue={creating ? '' : profile.phone} required /></Field>
                <Field label="Preferred communication" hint="Routing preference only; this does not constitute consent."><Select value="Email" label="Preferred communication"><option>Email</option><option>Phone</option><option>Mail</option></Select></Field>
              </FormSection>

              <FormSection title="Mailing address">
                <Field label="Street address"><input defaultValue={creating ? '' : profile.street} /></Field>
                <Field label="Address line 2" hint="Optional."><input /></Field>
                <div className="cw-address-grid">
                  <Field label="City"><input defaultValue={creating ? '' : profile.city} /></Field>
                  <Field label="State"><Select value={creating ? 'MI' : profile.state} label="State"><option>MI</option><option>IL</option><option>NY</option><option>CA</option></Select></Field>
                  <Field label="ZIP code"><input defaultValue={creating ? '' : profile.zip} /></Field>
                </div>
              </FormSection>

              <div className="cw-info"><Icon name="info" size={19} /><p>Organization contacts are managed in the Contacts tab. A preferred contact is used for routine client communications only.</p></div>
            </div>
          ) : activeTab === 'Contacts' ? (
            <div id="tabContacts">
            <ContactsWorkspace
              contacts={contacts[selectedName] ?? []}
              selectedContactId={selectedContactId}
              draft={contactDraft}
              includeInactive={includeInactive}
              adding={addingContact}
              onIncludeInactive={setIncludeInactive}
              onDraftChange={setContactDraft}
              onSelect={(contact) => { setSelectedContactId(contact.id); setContactDraft(contact); setAddingContact(false); }}
              onAdd={() => { setContactDraft(emptyContact()); setSelectedContactId(''); setAddingContact(true); }}
              onDeactivate={() => {
                if (!selectedContactId) return;
                setContacts((current) => ({ ...current, [selectedName]: (current[selectedName] ?? []).map((contact) => contact.id === selectedContactId ? { ...contact, isActive: false, isPrimary: false } : contact) }));
                setContactDraft((current) => ({ ...current, isActive: false, isPrimary: false }));
              }}
            />
            </div>
          ) : <div id="tabHistory" className="cw-tab-placeholder"><span>{activeTab.toUpperCase()}</span><h3>{activeTab}</h3><p>This client’s {activeTab.toLowerCase()} workspace is ready for connected records.</p></div>}
          </div>
        </div>
        <footer className="cw-actions">
          <button type="button" onClick={() => {
            if (activeTab === 'Contacts') {
              const selected = contacts[selectedName]?.find((contact) => contact.id === selectedContactId)
                ?? contacts[selectedName]?.find((contact) => contact.isActive);
              setContactDraft(selected ?? emptyContact());
              setSelectedContactId(selected?.id ?? '');
              setAddingContact(false);
              return;
            }
            setCreating(false);
            setSelectedName('Heritage Auto Collection');
            setActiveTab('Profile');
          }}>Cancel</button>
          <button type="submit">{activeTab === 'Contacts' ? (addingContact ? 'Add contact' : 'Save contact') : creating ? 'Create client' : 'Save changes'}</button>
        </footer>
      </section>
      </div>

      {saved && <div className="cw-toast" role="status"><span>✓</span><div><strong>{creating ? 'Client profile initialized' : 'Client saved'}</strong><p>Your changes were saved successfully.</p></div><button type="button" onClick={() => setSaved(false)} aria-label="Dismiss"><Icon name="close" size={15} /></button></div>}
    </form>
  );
}

function ContactsWorkspace({
  contacts,
  selectedContactId,
  draft,
  includeInactive,
  adding,
  onIncludeInactive,
  onDraftChange,
  onSelect,
  onAdd,
  onDeactivate,
}: {
  contacts: Contact[];
  selectedContactId: string;
  draft: Contact;
  includeInactive: boolean;
  adding: boolean;
  onIncludeInactive: (value: boolean) => void;
  onDraftChange: (contact: Contact) => void;
  onSelect: (contact: Contact) => void;
  onAdd: () => void;
  onDeactivate: () => void;
}) {
  const visibleContacts = contacts.filter((contact) => includeInactive || contact.isActive);
  const update = <K extends keyof Contact>(key: K, value: Contact[K]) => onDraftChange({ ...draft, [key]: value });

  return (
    <div className="cw-contacts">
      <header className="cw-contacts-heading">
        <div><span>CLIENT CONTACTS</span><h3>Contacts</h3><p>People linked to this client for routine communications and coordination.</p></div>
        <b>{contacts.filter((contact) => contact.isActive).length} active</b>
      </header>
      <div className="cw-contact-layout">
        <section className="cw-contact-list" aria-label="Client contacts">
          <div className="cw-contact-toolbar">
            <button className="primary" type="button" onClick={onAdd}><Icon name="plus" size={15} />Add contact</button>
            <button type="button" disabled={!selectedContactId}><Icon name="edit" size={14} />Edit</button>
            <button type="button" disabled={!selectedContactId || !draft.isActive} onClick={onDeactivate}><Icon name="minus" size={14} />Deactivate</button>
          </div>
          <label className="cw-check"><input type="checkbox" checked={includeInactive} onChange={(event) => onIncludeInactive(event.target.checked)} /><span><Icon name="check" size={12} /></span>Include inactive contacts</label>
          <div className="cw-contact-table">
            <div className="cw-contact-table-head"><span>Name</span><span>Title / Department</span><span>Email</span><span>Phone</span><span>Preferred</span><span>Status</span></div>
            {visibleContacts.map((contact) => (
              <button type="button" key={contact.id} className={`cw-contact-row ${selectedContactId === contact.id ? 'selected' : ''}`} onClick={() => onSelect(contact)}>
                <strong>{contact.displayName}</strong>
                <span>{contact.title || contact.department || '—'}</span>
                <span title={contact.email}>{contact.email}</span>
                <span>{contact.phone}</span>
                <span>{contact.isPrimary && <i><Icon name="check" size={11} /></i>}</span>
                <span><i className={contact.isActive ? 'active' : 'inactive'} />{contact.isActive ? 'Active' : 'Inactive'}</span>
              </button>
            ))}
            {!visibleContacts.length && <div className="cw-contact-empty"><strong>No contacts yet</strong><p>Add a contact to begin building this client’s communication list.</p><button type="button" onClick={onAdd}>Add first contact</button></div>}
          </div>
        </section>

        <section className="cw-contact-details" aria-label="Contact details">
          <div className="cw-contact-details-title"><span>{adding ? 'NEW CONTACT' : 'CONTACT RECORD'}</span><h3>{adding ? 'Add Contact' : draft.displayName || 'Contact Details'}</h3></div>
          <div className="cw-contact-fields">
            <Field label="First name" required><input value={draft.firstName} onChange={(event) => update('firstName', event.target.value)} required /></Field>
            <Field label="Last name" required><input value={draft.lastName} onChange={(event) => update('lastName', event.target.value)} required /></Field>
            <Field label="Title"><input value={draft.title} onChange={(event) => update('title', event.target.value)} /></Field>
            <Field label="Department"><input value={draft.department} onChange={(event) => update('department', event.target.value)} /></Field>
            <Field label="Email" required><input type="email" value={draft.email} onChange={(event) => update('email', event.target.value)} required /></Field>
            <Field label="Phone" required><input type="tel" value={draft.phone} onChange={(event) => update('phone', event.target.value)} required /></Field>
            <Field label="Alternate phone"><input type="tel" value={draft.alternatePhone} onChange={(event) => update('alternatePhone', event.target.value)} /></Field>
            <Field label="Preferred method"><Select value={draft.preferredContactMethod} onChange={(value) => update('preferredContactMethod', value as Contact['preferredContactMethod'])} label="Preferred communication method"><option>Email</option><option>Phone</option><option>SMS</option><option>Mail</option><option>Other</option></Select></Field>
            <label className="cw-contact-toggle"><span>Preferred contact</span><span><input type="checkbox" checked={draft.isPrimary} disabled={!draft.isActive} onChange={(event) => update('isPrimary', event.target.checked)} /><i><Icon name="check" size={12} /></i>Use for routine client communications</span></label>
            <Field label="Status"><Select value={draft.isActive ? 'Active' : 'Inactive'} onChange={(value) => { update('isActive', value === 'Active'); if (value === 'Inactive') update('isPrimary', false); }} label="Contact status"><option>Active</option><option>Inactive</option></Select></Field>
            <label className="cw-contact-notes"><span>Notes</span><textarea value={draft.notes} onChange={(event) => update('notes', event.target.value)} placeholder="Add internal context for this contact..." /></label>
          </div>
          <div className="cw-info"><Icon name="info" size={19} /><p>The preferred contact is used for routine client communications only. It does not establish engagement authority or report access.</p></div>
        </section>
      </div>
    </div>
  );
}

function FormSection({ title, children }: { title: string; children: ReactNode }) {
  return <section className="cw-form-section"><h3>{title}</h3><div className="cw-fields">{children}</div></section>;
}

function Field({ label, required, hint, children }: { label: string; required?: boolean; hint?: string; children: ReactNode }) {
  return <label className="cw-field"><span>{label}{required && <b> *</b>}</span><span>{children}{hint && <small>{hint}</small>}</span></label>;
}
