#!/usr/bin/env python3
"""Offline static validation. Does not run Unity, C#, providers, or agent behavior tests."""
import json, re, sys, zipfile, collections
from pathlib import Path

root = Path(__file__).resolve().parents[1]
checks, details = {}, {}
def check(name, condition, detail=None):
    checks[name] = 'PASS' if condition else 'FAIL'
    if detail is not None: details[name] = detail

def load(path): return json.loads((root / path).read_text(encoding='utf-8'))
def unique(xs): return len(xs) == len(set(xs))
json_paths = list(root.rglob('*.json'))
errors = []
for p in json_paths:
    try: json.loads(p.read_text(encoding='utf-8'))
    except Exception as e: errors.append(f'{p.relative_to(root)}: {e}')
check('json_parse', not errors, errors)
if errors: sys.exit(1)
cat = load('assets/algorithm-catalog.json')
entries = [e for d in cat['domains'] for e in d['entries']]
domains = {d['slug']: d for d in cat['domains']}
source_ids = set(re.findall(r'\|\s*(S\d+)\s*\|', (root/'references/sources.md').read_text()))
check('algorithm_count', cat['count'] == len(entries))
check('algorithm_unique_ids', unique([e['id'] for e in entries]))
check('algorithm_unique_names', unique([e['name'].strip().casefold() for e in entries]))
check('algorithm_fields', all(all(e.get(k) for k in ['id','name','useWhen','method','verification','domainSources']) and e['status']=='REFERENCE_CANDIDATE' for e in entries))
check('domain_ids_and_slugs', unique([d['id'] for d in cat['domains']]) and len(domains)==len(cat['domains']))
check('source_refs', all(set(e['domainSources']) <= source_ids for e in entries))
check('chapter_files', all((root/f'references/algorithms-{d["id"]}-{d["slug"]}.md').is_file() for d in cat['domains']))
check('chapter_record_ids', all(all(e['id'] in (root/f'references/algorithms-{d["id"]}-{d["slug"]}.md').read_text() for e in d['entries']) for d in cat['domains']))
catalogs = {name:load(f'assets/{name}.json') for name in ['subgenres','mechanic-recipes','asset-recipes','platform-profiles','design-patterns','subgenre-playbooks']}
for name,c in catalogs.items():
    check(name+'_count', c['count']==len(c['records']))
    check(name+'_ids', unique([e['id'] for e in c['records']]))
mechanics = {e['id']:e for e in catalogs['mechanic-recipes']['records']}
assets = {e['id']:e for e in catalogs['asset-recipes']['records']}
profiles = {e['id']:e for e in catalogs['subgenres']['records']}
playbooks = catalogs['subgenre-playbooks']; routes = playbooks['records']
families = {f['family']:f for f in playbooks['families']}
check('mechanic_algorithm_refs', all(set(m['algorithmDomains']) <= set(domains) and m['implementation'] and m['verification'] for m in mechanics.values()))
check('asset_recipe_fields', all(a['production'] and a['acceptance'] for a in assets.values()))
check('all_subgenres_routed', set(x['id'] for x in routes)==set(profiles))
check('all_families_routed', set(x['family'] for x in routes)==set(families))
check('family_file_refs', all((root/f['playbook']).is_file() and len(f['orderedSystems'])>=4 for f in families.values()))
check('subgenre_mechanic_refs', all(set(x['mechanicCandidateIds']) <= set(mechanics) and x['mechanicCandidateIds'] for x in routes))
check('subgenre_asset_refs', all(set(x['assetCandidateIds']) <= set(assets) and x['assetCandidateIds'] for x in routes))
check('subgenre_algorithm_refs', all(set(x['algorithmDomains']) <= set(domains) for x in routes))
check('subgenre_specific_contracts', all(x['name']==profiles[x['id']]['name'] and x['specificAcceptance']==profiles[x['id']]['acceptance'] and x['specificAssetBOM']==profiles[x['id']]['assetBOM'] and x['loop']==profiles[x['id']]['coreLoop'] and x['orderedProduction'] and x['fixture'] and x['status']=='REFERENCE_CANDIDATE' for x in routes))
check('subgenre_doc_sections', all(x['id'] in (root/x['familyPlaybook']).read_text() for x in routes))
phases=load('assets/master-workflow.json')['phases']; tasks=[t for p in phases for t in p['tasks']]
check('workflow_phase_order', [p['id'] for p in phases]==[f'{i:02d}' for i in range(len(phases))])
check('workflow_task_order', [t['id'] for t in tasks]==[f'T{i:03d}' for i in range(1,len(tasks)+1)])
check('workflow_task_contract', all(t['action'] and t['output'] and t['acceptance'] for t in tasks))
evals=load('evals/scenarios.json')['scenarios']; benchmarks=load('evals/game-benchmarks.json')['benchmarks']
check('eval_ids_and_status', unique([e['id'] for e in evals]) and all(e['result']=='NOT_RUN' and e['fixture'] and e['expected'] for e in evals))
check('benchmark_status', all(e.get('result',e.get('status'))=='NOT_RUN' for e in benchmarks))
skill=(root/'SKILL.md').read_text(); version=cat['version']
check('skill_metadata', skill.startswith('---\nname: unity-game-development\n') and f'version: "{version}"' in skill and skill.count('\n---\n')>=1)
check('skill_size', len(skill.splitlines())<500 and len(skill.encode())<40000)
check('active_routes', all(s in skill for s in ['references/master-workflow.md','references/autonomy.md','references/genre-playbooks/index.md','assets/subgenre-playbooks.json','references/unity-api-selection.md','references/asset-production-deepening.md','examples/unity-reference/README.md']))
# Markdown links outside code fences; path targets only (not external HTTP or anchors).
broken=[]
for p in root.rglob('*.md'):
    content=re.sub(r'```.*?```','',p.read_text(),flags=re.S)
    for link in re.findall(r'\]\(([^)\s]+)\)',content):
        if re.match(r'^[a-z]+:',link,re.I) or link.startswith('#'): continue
        dest=(p.parent/link.split('#',1)[0]).resolve()
        if not dest.is_file() and not dest.is_dir(): broken.append(f'{p.relative_to(root)} -> {link}')
check('local_markdown_links',not broken,broken)
cs=list((root/'examples/unity-reference').rglob('*.cs'))
check('reference_code_files_present', len(cs)==6 and all(p.stat().st_size>0 for p in cs))
check('reference_code_not_claimed_compiled','NOT_COMPILED' in (root/'examples/unity-reference/README.md').read_text())
# Optional verification against previous release archive. Never conflate missing baseline with PASS.
if len(sys.argv)>1:
    with zipfile.ZipFile(sys.argv[1]) as z:
        prefix='unity-game-development/'
        def old(n): return json.loads(z.read(prefix+n))
        prior=[e for d in old('assets/algorithm-catalog.json')['domains'] for e in d['entries']]
        new_by_id={e['id']:e for e in entries}
        check('preserve_baseline_algorithms', all(new_by_id.get(e['id'])==e for e in prior),len(prior))
        for name,now in [('mechanic-recipes',mechanics),('asset-recipes',assets),('subgenres',profiles)]:
            prior_rows=old(f'assets/{name}.json')['records'];check('preserve_baseline_'+name,all(now.get(e['id'])==e for e in prior_rows),len(prior_rows))
else:
    checks['preserve_baseline']='NOT_RUN'
counts={'algorithms':len(entries),'algorithmDomains':len(domains),'sourceGroups':len(source_ids),'subgenres':len(profiles),'genreFamilies':len(families),'mechanics':len(mechanics),'assetRecipes':len(assets),'platforms':len(catalogs['platform-profiles']['records']),'designPatterns':len(catalogs['design-patterns']['records']),'phases':len(phases),'tasks':len(tasks),'evals':len(evals),'benchmarks':len(benchmarks),'csharpSourceFiles':len(cs)}
report={'version':version,'type':'STATIC_ONLY','checks':checks,'counts':counts,'details':details,'liveUnity':'NOT_RUN','csharpCompilation':'NOT_RUN','providerCalls':'NOT_RUN','agentBehaviorEvals':'NOT_RUN','humanPlaytests':'NOT_RUN','benchmarkExecution':'NOT_RUN'}
(root/'evals/validation-report.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
sys.exit(1 if 'FAIL' in checks.values() else 0)
