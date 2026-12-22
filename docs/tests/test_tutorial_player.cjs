/* Node-only mocked DOM test. Run: node tests/test_tutorial_player.cjs */
const vm = require("node:vm"), fs = require("node:fs"), assert = require("node:assert/strict");
const path = require("node:path");
const make = hash => {
    const sections = [1,2,3].map(n => ({
        hidden:false,
        heading:{id:"step-"+n,focused:0,scrolled:0,focus(){this.focused++},scrollIntoView(){this.scrolled++}},
        querySelector(){return this.heading}
    }));
    const links = sections.map(x=>({
        hash:"#"+x.heading.id,attrs:{},
        setAttribute(k,v){this.attrs[k]=v},removeAttribute(k){delete this.attrs[k]}
    }));
    const listeners = {};
    const root={
        querySelectorAll(q){return q===".step-number"?links:sections},
        addEventListener(k,f){listeners[k]=f}
    };
    const window = {location:{hash},addEventListener(k,f){listeners[k]=f}};
    vm.runInNewContext(fs.readFileSync(path.join(__dirname,"../assets/tutorial-player.js"),"utf8"),
        {document:{querySelectorAll(){return [root]}},window,Map,Array,console});
    return {sections,links,window,listeners};
};
const activeIds = state => state.sections.filter(s=>!s.hidden).map(s=>s.heading.id);
const a=make("#step-2");
assert.deepEqual(activeIds(a),["step-2"]);
assert.equal(a.links[1].attrs["aria-current"],"step");
a.window.location.hash="#step-3";a.listeners.hashchange();
assert.deepEqual(activeIds(a),["step-3"]);
assert.equal(a.sections[2].heading.focused,1);
assert.equal(a.links[2].attrs["aria-current"],"step");
assert.equal(a.links[1].attrs["aria-current"],undefined);
a.window.location.hash="#main";a.listeners.hashchange();
assert.deepEqual(activeIds(a),["step-3"]);
a.window.location.hash="";a.listeners.hashchange();
assert.deepEqual(activeIds(a),["step-1"]);
assert.equal(a.sections[0].heading.focused,1);
assert.deepEqual(activeIds(make("#invalid")),["step-1"]);
console.log("PASS: initial selection, deep links, current step, focus, hash/history changes and skip-link logic (mocked DOM).");
