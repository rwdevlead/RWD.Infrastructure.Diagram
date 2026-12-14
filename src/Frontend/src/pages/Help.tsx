import React from 'react';

const HelpPage: React.FC = () => {
  return (
    <div className="help-page">
      <div className="page-header">
        <div className="page-title">
          <h1>Help & User Guide</h1>
          <p>Learn how to manage and visualize your homelab infrastructure inventory.</p>
        </div>
      </div>

      <div className="grid-1" style={{ gap: '2rem' }}>
        
        {/* Step-by-Step Overview */}
        <section className="card">
          <h2>Getting Started Workflow</h2>
          <p style={{ color: 'var(--text-secondary)', marginBottom: '1.5rem' }}>
            Follow these sequential steps to map your network architecture from physical servers up to applications and VLANs.
          </p>
          <div className="guide-steps" style={{ display: 'flex', flexDirection: 'column', gap: '1.5rem' }}>
            <div className="step-item" style={{ display: 'flex', gap: '1rem' }}>
              <div className="step-number" style={{
                background: 'linear-gradient(135deg, var(--accent-primary), var(--accent-secondary))',
                width: '28px', height: '28px', borderRadius: '50%', display: 'flex',
                alignItems: 'center', justifyContent: 'center', fontWeight: 'bold', flexShrink: 0
              }}>1</div>
              <div>
                <h4 style={{ color: 'var(--text-primary)' }}>Define Hardware Hosts</h4>
                <p style={{ color: 'var(--text-secondary)', fontSize: '0.9rem' }}>
                  Register your physical hypervisors, NAS drives, or mini PCs in the <strong>Hardware Hosts</strong> inventory. Specify CPU, RAM specs, and primary management IP addresses.
                </p>
              </div>
            </div>

            <div className="step-item" style={{ display: 'flex', gap: '1rem' }}>
              <div className="step-number" style={{
                background: 'linear-gradient(135deg, var(--accent-primary), var(--accent-secondary))',
                width: '28px', height: '28px', borderRadius: '50%', display: 'flex',
                alignItems: 'center', justifyContent: 'center', fontWeight: 'bold', flexShrink: 0
              }}>2</div>
              <div>
                <h4 style={{ color: 'var(--text-primary)' }}>Spin Up Virtual Machines (VMs)</h4>
                <p style={{ color: 'var(--text-secondary)', fontSize: '0.9rem' }}>
                  Link virtual machines to their physical hosts. This helps calculate aggregate compute/resource footprints per physical node automatically.
                </p>
              </div>
            </div>

            <div className="step-item" style={{ display: 'flex', gap: '1rem' }}>
              <div className="step-number" style={{
                background: 'linear-gradient(135deg, var(--accent-primary), var(--accent-secondary))',
                width: '28px', height: '28px', borderRadius: '50%', display: 'flex',
                alignItems: 'center', justifyContent: 'center', fontWeight: 'bold', flexShrink: 0
              }}>3</div>
              <div>
                <h4 style={{ color: 'var(--text-primary)' }}>Register Applications & Services</h4>
                <p style={{ color: 'var(--text-secondary)', fontSize: '0.9rem' }}>
                  Document containers, web services, or ports running inside your VMs or Hardware hosts. Toggle HTTPS for quick-access links from the dashboard list.
                </p>
              </div>
            </div>

            <div className="step-item" style={{ display: 'flex', gap: '1rem' }}>
              <div className="step-number" style={{
                background: 'linear-gradient(135deg, var(--accent-primary), var(--accent-secondary))',
                width: '28px', height: '28px', borderRadius: '50%', display: 'flex',
                alignItems: 'center', justifyContent: 'center', fontWeight: 'bold', flexShrink: 0
              }}>4</div>
              <div>
                <h4 style={{ color: 'var(--text-primary)' }}>Map Storage Pools & Network Shares</h4>
                <p style={{ color: 'var(--text-secondary)', fontSize: '0.9rem' }}>
                  Register Storage Pools (identifying RAID type and disk format) on your hosts. Add Network Shares exports (SMB, NFS, iSCSI) linked to these storage pools.
                </p>
              </div>
            </div>

            <div className="step-item" style={{ display: 'flex', gap: '1rem' }}>
              <div className="step-number" style={{
                background: 'linear-gradient(135deg, var(--accent-primary), var(--accent-secondary))',
                width: '28px', height: '28px', borderRadius: '50%', display: 'flex',
                alignItems: 'center', justifyContent: 'center', fontWeight: 'bold', flexShrink: 0
              }}>5</div>
              <div>
                <h4 style={{ color: 'var(--text-primary)' }}>Configure VLANs & Subnets</h4>
                <p style={{ color: 'var(--text-secondary)', fontSize: '0.9rem' }}>
                  Organize network interfaces by VLAN subnets. Assign custom colors to make the visual topology diagrams immediately recognizable.
                </p>
              </div>
            </div>
          </div>
        </section>

        {/* Feature Specific Instructions */}
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(320px, 1fr))', gap: '1.5rem' }}>
          
          <div className="card">
            <h3>Topology Map Controls</h3>
            <ul style={{ paddingLeft: '1.25rem', color: 'var(--text-secondary)', display: 'flex', flexDirection: 'column', gap: '0.5rem', marginTop: '1rem' }}>
              <li><strong>Node Dragging:</strong> Left-click and drag nodes to arrange them. Positions are saved automatically.</li>
              <li><strong>Filters:</strong> Toggle categories (e.g. hide storage or apps) to isolate segments of your homelab.</li>
              <li><strong>Layout Modes:</strong> Choose <em>Preserve</em> to keep custom dragged layouts, or run <em>Cose</em> / <em>Grid</em> / <em>Hierarchy</em> for automated organization.</li>
              <li><strong>Sidebar Panel:</strong> Click any node in the viewport to view its linked specs, IP addresses, and custom tags.</li>
            </ul>
          </div>

          <div className="card">
            <h3>Knowledge Wiki (Docs)</h3>
            <ul style={{ paddingLeft: '1.25rem', color: 'var(--text-secondary)', display: 'flex', flexDirection: 'column', gap: '0.5rem', marginTop: '1rem' }}>
              <li><strong>Hierarchical Trees:</strong> Create nested parent-child document structures for system books or runbooks.</li>
              <li><strong>Markdown Support:</strong> Write rich logs using markdown codes, titles, tables, checklists, and code formatting.</li>
              <li><strong>Easy Editing:</strong> Add new nodes via the navigation sidebar, and write code snippets inside the central viewport editor.</li>
            </ul>
          </div>

          <div className="card">
            <h3>Search, Backup & Migration</h3>
            <ul style={{ paddingLeft: '1.25rem', color: 'var(--text-secondary)', display: 'flex', flexDirection: 'column', gap: '0.5rem', marginTop: '1rem' }}>
              <li><strong>Global Search:</strong> Use the top navigation search field (active on 2+ characters) to instantly jump across categories.</li>
              <li><strong>Backup / Restore:</strong> Navigate to <em>Settings</em> to export the entire SQLite database as a single JSON file.</li>
              <li><strong>Data Loading:</strong> Drag or upload any valid exported JSON configuration to restore your diagrams onto another instance.</li>
            </ul>
          </div>

          <div className="card">
            <h3>About & License</h3>
            <p style={{ color: 'var(--text-secondary)', marginTop: '1rem', lineHeight: 1.6 }}>
              InfraDraw is licensed under the <strong>MIT License</strong>.
            </p>
            <p style={{ color: 'var(--text-muted)', marginTop: '0.5rem', fontSize: '0.9rem' }}>
              © 2026 Real World Developers
            </p>
          </div>

        </div>

      </div>
    </div>
  );
};

export default HelpPage;
