import {NavLink} from "react-router-dom";

export default function NavItem({to, children}) {
    return (
        <NavLink to={to} className="text-white hover:text-gray-400">
            {children}
        </NavLink>
    )
}