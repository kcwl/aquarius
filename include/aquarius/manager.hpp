#pragma once
#include <aquarius/detail/manager.hpp>
#include <aquarius/ip/tcp.hpp>


namespace aquarius
{
	using tcp_manager = detail::manager<tcp::session_type>;
}

#define TCPM aquarius::tcp_manager::get_mutable_instance() 